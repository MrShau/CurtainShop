import { Contact, Phone, PhoneCall, Search, ShoppingBag } from "lucide-react";
import { useState } from "react";
import { Link, Outlet, useNavigate } from "react-router";

export default function CustomerLayout() {

    const navigate = useNavigate();
    const [searchQuery, setSearchQuery] = useState("");

    const handleSearch = (e: React.SubmitEvent) => {
        e.preventDefault();
        if (searchQuery.trim() !== "") {
            navigate(`/search?query=${encodeURIComponent(searchQuery)}`);
        }
    }

    return (
        <div className="min-h-screen bg-background">
            <header className="bg-card border-b border-border sticky top-0 z-50">
                <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
                    <div className="flex items-center justify-between h-20">
                        <Link to="/" className="flex items-center gap-2">
                            <ShoppingBag className="w-8 h-8 text-primary" />
                            <span className="text-2xl text-primary">ЛираШторы</span>
                        </Link>

                        <form onSubmit={handleSearch} className="flex-1 max-w-xl mx-8">
                            <div className="relative">
                                <Search className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground" />
                                <input
                                    type="text"
                                    value={searchQuery}
                                    onChange={(e) => setSearchQuery(e.target.value)}
                                    placeholder="Поиск..."
                                    className="w-full pl-12 pr-4 py-3 bg-input-background rounded-xl border border-border focus:outline-none focus:ring-2 focus:ring-ring"
                                />
                            </div>
                        </form>

                        <nav className="flex items-center gap-6">
                            <Link to="/catalog" className="text-foreground hover:text-primary transition-colors">Каталог</Link>
                            <button className="inline-flex gap-2 cursor-pointer items-center px-5 py-2 bg-primary text-primary-foreground rounded-xl hover:bg-primary/90 transition-colors">
                                Контакты <Phone className="w-5 h-5" />
                            </button>
                        </nav>
                    </div>
                </div>
            </header>

            <main>
                <Outlet />
            </main>

            <footer className="bg-card border-t border-border mt-20">
                <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
                    <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
                        <div>
                            <div className="flex items-center gap-2 mb-4">
                                <ShoppingBag className="w-6 h-6 text-primary" />
                                <span className="text-lg font-semibold text-primary">ЛираШторы</span>
                            </div>
                            <p className="text-muted-foreground">
                                Мы предлагаем широкий ассортимент штор и аксессуаров для вашего дома. Качество и стиль - наш приоритет.
                            </p>
                        </div>
                        <div>
                            <h3 className="mb-4">Магазин</h3>
                            <ul className="space-y-2 text-muted-foreground">
                                <li><Link to="/catalog">Каталог</Link></li>
                                <li><Link to="/about">О нас</Link></li>
                                <li><Link to="/contacts">Контакты</Link></li>
                            </ul>
                        </div>
                        <div>
                            <h3 className="mb-4">Контакты</h3>
                            <ul className="space-y-2 text-muted-foreground">
                                <li className="flex items-center gap-2"><PhoneCall className="w-4 h-4" /> +7 (123) 456-78-90</li>
                                <li className="flex items-center gap-2"><Contact className="w-4 h-4" /> info@lira-shopy.ru</li>
                            </ul>
                        </div>
                    </div>
                    <div className="mt-8 pt-8 border-t border-border text-center text-muted-foreground">
                        <p>&copy; 2026 ЛираШторы. Все права защищены.</p>
                    </div>
                </div>
            </footer>
        </div>
    )
}