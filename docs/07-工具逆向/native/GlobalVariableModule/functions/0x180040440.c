// rea decompile_all
// name: FUN_180040440
// address: 0x180040440
// body: available
// range: 0x180040440-0x1800404f1 inclusive
// range: 0x1800404f5-0x18004054d inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800404ed to 0x180050a8c MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


facet * FUN_180040440(locale *param_1)

{
  __uint64 _Var1;
  facet *local_58;
  facet *local_50;
  facet *local_48;
  _Lockit local_40 [8];
  facet *local_38;
  __uint64 local_30;
  undefined8 local_28;
  bad_cast local_20 [32];
  
  local_28 = 0xfffffffffffffffe;
  std::_Lockit::_Lockit(local_40,0);
  local_58 = DAT_180068160;
  local_30 = std::locale::id::operator_unsigned___int64((id *)id_exref);
  local_50 = (facet *)FUN_18001b390((longlong *)param_1,local_30);
  if (local_50 == (facet *)0x0) {
    if (local_58 == (facet *)0x0) {
      _Var1 = std::codecvt<char,char,int>::_Getcat(&local_58,param_1);
      if (_Var1 == 0xffffffffffffffff) {
        std::bad_cast::bad_cast(local_20,"bad cast");
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_20,(ThrowInfo *)&DAT_180064860);
      }
      local_50 = local_58;
      DAT_180068160 = local_58;
      local_48 = local_58;
      (**(code **)(*(longlong *)local_58 + 8))(local_58);
      Facet_Register(local_48);
    }
    else {
      local_50 = local_58;
    }
  }
  local_38 = local_50;
  std::_Lockit::~_Lockit(local_40);
  return local_38;
}

