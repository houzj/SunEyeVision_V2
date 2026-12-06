// rea decompile_all
// name: FUN_18001fe40
// address: 0x18001fe40
// body: available
// range: 0x18001fe40-0x18001ff6c inclusive
// range: 0x18001ff6e-0x18001ffb5 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001ff68 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001fe40(longlong param_1,undefined8 param_2)

{
  size_t sVar1;
  size_t sVar2;
  undefined8 uVar3;
  int *piVar4;
  undefined1 auStack_2d8 [32];
  undefined8 local_2b8;
  undefined1 local_2b0 [56];
  undefined1 local_278 [32];
  undefined1 local_258 [32];
  undefined **local_238;
  undefined1 *local_230;
  size_t local_228;
  undefined8 local_220;
  undefined1 local_218 [512];
  ulonglong local_18;
  
  local_2b8 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_2d8;
  memset(&local_238,0,0x218);
  local_228 = 0;
  local_238 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  local_230 = local_218;
  local_220 = 500;
  (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
            (*(longlong **)(param_1 + 0x10),param_2,&local_238);
  *(longlong *)(param_1 + 0x50) = *(longlong *)(param_1 + 0x50) + local_228;
  if (*(ulonglong *)(param_1 + 0x40) < *(ulonglong *)(param_1 + 0x50)) {
    FUN_180020740(param_1);
    *(size_t *)(param_1 + 0x50) = local_228;
  }
  sVar1 = local_228;
  sVar2 = fwrite(local_230,1,local_228,*(FILE **)(param_1 + 0x60));
  if (sVar2 != sVar1) {
    uVar3 = FUN_1800111a0(local_258,param_1 + 0x68);
    uVar3 = FUN_18001e2a0(local_278,"Failed writing to file ",uVar3);
    piVar4 = _errno();
    FUN_180010cd0(local_2b0,uVar3,*piVar4);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_2b0,(ThrowInfo *)&DAT_18005a640);
  }
  local_238 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  if (local_230 != local_218) {
    operator_delete(local_230);
  }
  return;
}

