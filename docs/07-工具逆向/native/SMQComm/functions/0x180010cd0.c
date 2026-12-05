// rea decompile_all
// name: FUN_180010cd0
// address: 0x180010cd0
// body: available
// range: 0x180010cd0-0x180010e48 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

exception * FUN_180010cd0(exception *param_1,undefined8 *param_2,undefined4 param_3)

{
  exception *peVar1;
  exception *peVar2;
  undefined1 auStack_298 [32];
  undefined8 *local_278;
  undefined8 uStack_270;
  ulonglong local_260;
  exception *local_258;
  undefined8 local_250;
  undefined **local_248;
  undefined1 *local_240;
  undefined8 local_238;
  undefined8 local_230;
  undefined1 local_228 [512];
  ulonglong local_28;
  
  local_250 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_298;
  local_258 = param_1;
  std::exception::exception(param_1);
  *(undefined ***)param_1 = spdlog::spdlog_ex::vftable;
  peVar1 = param_1 + 0x18;
  *(undefined8 *)(param_1 + 0x30) = 0xf;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *peVar1 = (exception)0x0;
  memset(&local_248,0,0x218);
  local_238 = 0;
  local_248 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  local_240 = local_228;
  local_230 = 500;
  local_278 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    local_278 = (undefined8 *)*param_2;
  }
  uStack_270 = param_2[2];
  FUN_1800109f0(&local_248,param_3,&local_278);
  peVar2 = (exception *)FUN_18001cab0(&local_278,&local_248);
  if (peVar1 != peVar2) {
    if (0xf < *(ulonglong *)(param_1 + 0x30)) {
      operator_delete(*(void **)peVar1);
    }
    *(undefined8 *)(param_1 + 0x30) = 0xf;
    *(undefined8 *)(param_1 + 0x28) = 0;
    *peVar1 = (exception)0x0;
    FUN_1800060f0(peVar1,peVar2);
  }
  if (0xf < local_260) {
    operator_delete(local_278);
  }
  local_248 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  if (local_240 != local_228) {
    operator_delete(local_240);
  }
  return param_1;
}

