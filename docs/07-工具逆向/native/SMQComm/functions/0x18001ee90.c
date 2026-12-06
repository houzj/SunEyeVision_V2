// rea decompile_all
// name: FUN_18001ee90
// address: 0x18001ee90
// body: available
// range: 0x18001ee90-0x18001ef7c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18001ee90(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  facet *this;
  undefined8 uVar2;
  char *pcVar3;
  facet *pfVar4;
  facet *pfVar5;
  undefined8 uVar6;
  _Locinfo local_80 [104];
  
  uVar6 = 0xfffffffffffffffe;
  pfVar4 = (facet *)0x0;
  if (*param_1 == 0) {
    this = operator_new(0x30);
    pfVar5 = pfVar4;
    if (this != (facet *)0x0) {
      *(undefined8 *)this = 0;
      *(undefined8 *)(this + 8) = 0;
      *(undefined8 *)(this + 0x10) = 0;
      *(undefined8 *)(this + 0x18) = 0;
      *(undefined8 *)(this + 0x20) = 0;
      *(undefined8 *)(this + 0x28) = 0;
      lVar1 = *param_2;
      if (lVar1 == 0) {
        pcVar3 = "";
      }
      else {
        pcVar3 = *(char **)(lVar1 + 0x28);
        if (pcVar3 == (char *)0x0) {
          pcVar3 = (char *)(lVar1 + 0x30);
        }
      }
      uVar2 = std::_Locinfo::_Locinfo(local_80,pcVar3);
      pfVar4 = (facet *)0x1;
      std::locale::facet::facet(this,0);
      *(undefined ***)this = std::numpunct<wchar_t>::vftable;
      FUN_18001f400(this,uVar2,param_3,param_4,uVar6);
      pfVar5 = this;
    }
    *param_1 = (longlong)pfVar5;
    if (pfVar4 != (facet *)0x0) {
      std::_Locinfo::~_Locinfo(local_80);
    }
  }
  return 4;
}

