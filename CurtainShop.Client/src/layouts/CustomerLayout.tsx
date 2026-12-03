import { ShoppingBag } from "lucide-react";
import { Link, Outlet } from "react-router";

export default function CustomerLayout() {
    return (
        <div className="min-h-screen bg-background">
            <header className="bg-card border-b border-border sticky top-0 z-50">
                <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
                    <div className="flex items-center justify-between h-20">
                        <Link to="/" className="flex items-center gap-2">
                            <ShoppingBag className="w-8 h-8 text-primary" />
                            <span className="text-2xl text-primary">ЛираШторы</span>
                        </Link>
                    </div>
                </div>
            </header>
        </div>
    )
}