// rea decompile_all
// name: FUN_18000b9a0
// address: 0x18000b9a0
// body: available
// range: 0x18000b9a0-0x18000ba83 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000b9a0(longlong param_1,facet *param_2)

{
  undefined4 uVar1;
  _Locimp *this;
  __uint64 _Var2;
  undefined8 *puVar3;
  
  uVar1 = DAT_18001d908;
  *(facet **)(param_1 + 8) = param_2;
  *(undefined4 *)(param_1 + 0x58) = uVar1;
  this = std::locale::_Locimp::_New_Locimp(*(_Locimp **)(param_1 + 0x10));
  if (param_2 != (facet *)0x0) {
    _Var2 = std::locale::id::operator_unsigned___int64((id *)id_exref);
    std::locale::_Locimp::_Addfac(this,param_2,_Var2);
    _Var2 = std::codecvt<wchar_t,char,int>::_Getcat((facet **)0x0,(locale *)0x0);
    if (_Var2 != 0xffffffffffffffff) {
      *(undefined4 *)(this + 0x20) = 0;
      std::_Yarn<char>::operator=((_Yarn<char> *)(this + 0x28),"*");
    }
  }
  if (*(_Locimp **)(param_1 + 0x10) != this) {
    puVar3 = (undefined8 *)(**(code **)(*(longlong *)*(_Locimp **)(param_1 + 0x10) + 0x10))();
    if (puVar3 != (undefined8 *)0x0) {
      (**(code **)*puVar3)(puVar3,1);
    }
    *(_Locimp **)(param_1 + 0x10) = this;
    (**(code **)(*(longlong *)this + 8))(this);
  }
  if (this != (_Locimp *)0x0) {
    puVar3 = (undefined8 *)(**(code **)(*(longlong *)this + 0x10))(this);
    if (puVar3 != (undefined8 *)0x0) {
      (**(code **)*puVar3)(puVar3,1);
    }
  }
  *(undefined8 *)(param_1 + 0x60) = 0;
  return;
}

