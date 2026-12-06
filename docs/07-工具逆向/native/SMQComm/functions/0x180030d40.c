// rea decompile_all
// name: FUN_180030d40
// address: 0x180030d40
// body: available
// range: 0x180030d40-0x180030e3f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180030d40(u_long *param_1,void *param_2,int param_3,undefined8 *param_4)

{
  undefined8 uVar1;
  u_short uVar2;
  u_short uVar3;
  u_long uVar4;
  u_long uVar5;
  u_long uVar6;
  u_long uVar7;
  longlong lVar8;
  _FILETIME local_res8;
  undefined8 local_28;
  
  uVar1 = *(undefined8 *)(param_1 + 4);
  uVar4 = htonl(*param_1);
  GetSystemTimeAsFileTime(&local_res8);
  lVar8 = (longlong)local_res8 / 10 + -0x295e9648864000;
  uVar5 = htonl((u_long)((ulonglong)lVar8 >> 0x20));
  uVar6 = htonl((u_long)lVar8);
  uVar7 = htonl(param_1[3]);
  uVar2 = htons((u_short)param_1[4]);
  uVar3 = htons(*(u_short *)((longlong)param_1 + 0x12));
  local_28._4_4_ = (undefined4)((ulonglong)uVar1 >> 0x20);
  local_28._0_4_ = CONCAT22(uVar3,uVar2);
  *param_4 = CONCAT44(uVar5,uVar4);
  param_4[1] = CONCAT44(uVar7,uVar6);
  param_4[2] = local_28;
  memcpy(param_4 + 3,param_2,(longlong)param_3);
  return 1;
}

