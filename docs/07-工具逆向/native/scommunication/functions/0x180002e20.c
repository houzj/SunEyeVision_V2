// rea decompile_all
// name: HKR_COMM_DestroyHandle
// address: 0x180002e20
// body: available
// range: 0x180002e20-0x180002f00 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 HKR_COMM_DestroyHandle(undefined8 *param_1)

{
  int iVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined1 auStack_38 [32];
  longlong *local_18;
  ulonglong local_10;
  
                    /* 0x2e20  334  HKR_COMM_DestroyHandle */
  local_10 = DAT_18001c000 ^ (ulonglong)auStack_38;
  if (param_1 == (undefined8 *)0x0) {
    return 0xe0000001;
  }
  iVar1 = _Mtx_lock(&DAT_18001d870);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  plVar2 = (longlong *)DAT_18001d860[1];
  plVar4 = DAT_18001d860;
  if (*(char *)(DAT_18001d860[1] + 0x19) == '\0') {
    do {
      if ((undefined8 *)plVar2[4] < param_1) {
        plVar3 = (longlong *)plVar2[2];
      }
      else {
        plVar3 = (longlong *)*plVar2;
        plVar4 = plVar2;
      }
      plVar2 = plVar3;
    } while (*(char *)((longlong)plVar3 + 0x19) == '\0');
    if ((plVar4 != DAT_18001d860) && (local_18 = plVar4, (undefined8 *)plVar4[4] <= param_1))
    goto LAB_180002eaf;
  }
  local_18 = DAT_18001d860;
LAB_180002eaf:
  if (local_18 != DAT_18001d860) {
    FUN_180003390(plVar4,&local_18,local_18);
  }
  iVar1 = _Mtx_unlock(&DAT_18001d870);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  (**(code **)*param_1)(param_1,1);
  return 0;
}

