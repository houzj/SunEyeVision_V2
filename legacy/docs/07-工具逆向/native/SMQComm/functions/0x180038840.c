// rea decompile_all
// name: FUN_180038840
// address: 0x180038840
// body: available
// range: 0x180038840-0x1800389a7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180038840(undefined8 *param_1,undefined8 *param_2)

{
  int iVar1;
  void *pvVar2;
  uint local_res18 [4];
  
  if (DAT_18005f2e0 == (code *)0x0) {
    if (param_2 != (undefined8 *)0x0) {
      *param_2 = 0;
    }
  }
  else if (param_2 != (undefined8 *)0x0) {
    local_res18[0] = 0;
    iVar1 = (*DAT_18005f2e0)(0x17,0x3c,0,*param_2,local_res18);
    if (iVar1 == 0x6f) {
      pvVar2 = malloc((ulonglong)local_res18[0]);
      *param_2 = pvVar2;
      if ((pvVar2 == (void *)0x0) ||
         (iVar1 = (*DAT_18005f2e0)(0x17,0x3c,0,pvVar2,local_res18), iVar1 == 0)) goto LAB_1800388d1;
      free((void *)*param_2);
    }
    *param_2 = 0;
  }
LAB_1800388d1:
  if (DAT_18005f2f0 == (code *)0x0) {
    return 0xffffffff;
  }
  local_res18[0] = 0;
  iVar1 = (*DAT_18005f2f0)(0);
  if (iVar1 != 0) {
    if (iVar1 != 0x6f) {
      FUN_1800394b0("schina GetAdapterList_Inter_Windows GetAdaptersInfo 1st error\n");
      return 0xffffffff;
    }
    pvVar2 = malloc((ulonglong)local_res18[0]);
    *param_1 = pvVar2;
    if (pvVar2 == (void *)0x0) {
      FUN_1800394b0("schina GetAdapterList_Inter_Windows malloc memory 2nd error\n");
      return 0xffffffff;
    }
    memset(pvVar2,0,(longlong)(int)local_res18[0]);
    iVar1 = (*DAT_18005f2f0)(pvVar2,local_res18);
    if (iVar1 != 0) {
      free((void *)*param_1);
      *param_1 = 0;
      FUN_1800394b0("schina GetAdapterList_Inter_Windows GetAdaptersInfo 2nd error\n");
      return 0xffffffff;
    }
  }
  return 0;
}

