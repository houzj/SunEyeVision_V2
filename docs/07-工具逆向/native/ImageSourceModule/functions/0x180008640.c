// rea decompile_all
// name: FUN_180008640
// address: 0x180008640
// body: available
// range: 0x180008640-0x1800087f3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180008640(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  char cVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *local_res8;
  int local_res10 [2];
  
  local_res10[0] = (int)param_2;
  plVar3 = *(longlong **)(param_1 + 0x60);
  plVar1 = (longlong *)(param_1 + 0x60);
  cVar2 = *(char *)(plVar3[1] + 0x19);
  local_res8 = plVar3;
  plVar6 = (longlong *)plVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)((longlong)plVar6 + 0x1c) < local_res10[0]) {
      plVar5 = (longlong *)plVar6[2];
      plVar6 = local_res8;
    }
    else {
      plVar5 = (longlong *)*plVar6;
    }
    local_res8 = plVar6;
    plVar6 = plVar5;
    cVar2 = *(char *)((longlong)plVar5 + 0x19);
  }
  if ((local_res8 == plVar3) || (local_res10[0] < *(int *)((longlong)local_res8 + 0x1c))) {
    local_res8 = plVar3;
  }
  plVar6 = (longlong *)plVar3[1];
  if (local_res8 == plVar3) {
    cVar2 = *(char *)((longlong)plVar6 + 0x19);
    plVar5 = plVar3;
    while (cVar2 == '\0') {
      if (*(int *)((longlong)plVar6 + 0x1c) < local_res10[0]) {
        plVar4 = (longlong *)plVar6[2];
        plVar6 = plVar5;
      }
      else {
        plVar4 = (longlong *)*plVar6;
      }
      plVar5 = plVar6;
      plVar6 = plVar4;
      cVar2 = *(char *)((longlong)plVar4 + 0x19);
    }
    if ((plVar5 == plVar3) ||
       (local_res8 = plVar5, local_res10[0] < *(int *)((longlong)plVar5 + 0x1c))) {
      local_res8 = (longlong *)local_res10;
      plVar3 = (longlong *)FUN_1800099c0(plVar1,param_2,&local_res8);
      FUN_180009a00(plVar1,&local_res8,plVar5,(int *)((longlong)plVar3 + 0x1c),plVar3);
    }
    *(undefined4 *)(local_res8 + 4) = 0;
  }
  else {
    cVar2 = *(char *)((longlong)plVar6 + 0x19);
    plVar5 = plVar3;
    while (cVar2 == '\0') {
      if (*(int *)((longlong)plVar6 + 0x1c) < local_res10[0]) {
        plVar4 = (longlong *)plVar6[2];
        plVar6 = plVar5;
      }
      else {
        plVar4 = (longlong *)*plVar6;
      }
      plVar5 = plVar6;
      plVar6 = plVar4;
      cVar2 = *(char *)((longlong)plVar4 + 0x19);
    }
    if ((plVar5 == plVar3) ||
       (local_res8 = plVar5, local_res10[0] < *(int *)((longlong)plVar5 + 0x1c))) {
      local_res8 = (longlong *)local_res10;
      plVar3 = (longlong *)FUN_1800099c0(plVar1,param_2,&local_res8);
      FUN_180009a00(plVar1,&local_res8,plVar5,(int *)((longlong)plVar3 + 0x1c),plVar3);
    }
    *(int *)(local_res8 + 4) = (int)local_res8[4] + 1;
  }
  plVar3 = (longlong *)*plVar1;
  cVar2 = *(char *)(plVar3[1] + 0x19);
  plVar6 = plVar3;
  plVar5 = (longlong *)plVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)((longlong)plVar5 + 0x1c) < local_res10[0]) {
      plVar4 = (longlong *)plVar5[2];
      plVar5 = plVar6;
    }
    else {
      plVar4 = (longlong *)*plVar5;
    }
    plVar6 = plVar5;
    plVar5 = plVar4;
    cVar2 = *(char *)((longlong)plVar4 + 0x19);
  }
  if ((plVar6 != plVar3) && (*(int *)((longlong)plVar6 + 0x1c) <= local_res10[0])) {
    return (int)plVar6[4];
  }
  local_res8 = (longlong *)local_res10;
  plVar3 = (longlong *)FUN_1800099c0(plVar1,plVar3,&local_res8);
  FUN_180009a00(plVar1,&local_res8,plVar6,(int *)((longlong)plVar3 + 0x1c),plVar3);
  return (int)local_res8[4];
}

