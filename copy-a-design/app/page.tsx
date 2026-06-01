export default function Home() {
  return (
    <main className="min-h-screen flex items-center justify-center p-8">
      <div className="max-w-xl text-center space-y-4">
        <h1 className="text-3xl font-semibold tracking-tight">Blank canvas</h1>
        <p className="text-base opacity-80">
          This is a starter Next.js + Tailwind page. Drop a screenshot you want
          to recreate into <code className="font-mono">references/</code> and
          ask your agent to rebuild it on this page.
        </p>
        <p className="text-sm opacity-60">
          Edit <code className="font-mono">app/page.tsx</code> to get started,
          or just hand the screenshot to your agent and let it overwrite this
          file.
        </p>
      </div>
    </main>
  );
}
