// rea decompile_all
// name: std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::underflow
// address: 0x1800249b0
// body: available
// range: 0x1800249b0-0x180024a0e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Single Match
    protected: virtual int __cdecl std::basic_stringbuf<char,struct std::char_traits<char>,class
   std::allocator<char> >::underflow(void) __ptr64
   
   Libraries: Visual Studio 2012 Release, Visual Studio 2015 Release */

int __thiscall
std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::underflow
          (basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_> *this)

{
  byte *pbVar1;
  byte *pbVar2;
  
  pbVar1 = *(byte **)*(int **)(this + 0x38);
  if (pbVar1 != (byte *)0x0) {
    if (pbVar1 < pbVar1 + **(int **)(this + 0x50)) {
      return (int)*pbVar1;
    }
    if (((((byte)this[0x70] & 4) == 0) &&
        (pbVar2 = (byte *)**(undefined8 **)(this + 0x40), pbVar2 != (byte *)0x0)) &&
       ((pbVar1 < pbVar2 || (pbVar1 < *(byte **)(this + 0x68))))) {
      if (*(byte **)(this + 0x68) < pbVar2) {
        *(byte **)(this + 0x68) = pbVar2;
      }
      **(int **)(this + 0x50) = (int)*(undefined8 *)(this + 0x68) - **(int **)(this + 0x38);
      return (int)*(byte *)**(undefined8 **)(this + 0x38);
    }
  }
  return -1;
}

