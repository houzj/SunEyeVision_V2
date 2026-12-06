// rea decompile_all
// name: FUN_180010c80
// address: 0x180010c80
// body: available
// range: 0x180010c80-0x180010e29 inclusive
// range: 0x180010e2c-0x180010e5d inclusive
// range: 0x180010e60-0x180010e91 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


byte * FUN_180010c80(longlong *param_1,byte *param_2,int *param_3)

{
  undefined4 uVar1;
  char cVar2;
  byte *pbVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  char *pcVar6;
  longlong lVar7;
  byte *local_res10;
  undefined8 *local_18;
  
  local_18 = (undefined8 *)0x0;
  local_res10 = param_2;
  while( true ) {
    if (local_res10 == (byte *)0x0) {
      return (byte *)0x0;
    }
    pbVar3 = (byte *)FUN_18000d450(local_res10,param_3);
    if (*pbVar3 == 0) {
      FUN_18000d8b0(param_1);
      FUN_180011cb0(param_1[1],6,(int)param_1[6],"XMLElement name=%s");
      return (byte *)0x0;
    }
    uVar4 = FUN_18000d4d0(*pbVar3);
    if ((uVar4 & 0xff) == 0) {
      if (*pbVar3 == 0x3e) {
        return pbVar3 + 1;
      }
      if ((*pbVar3 == 0x2f) && (pbVar3[1] == 0x3e)) {
        *(undefined4 *)(param_1 + 0xd) = 1;
        return pbVar3 + 2;
      }
      FUN_180011cb0(param_1[1],6,(int)param_1[6],(char *)0x0);
      return (byte *)0x0;
    }
    puVar5 = FUN_180010ef0((longlong)param_1);
    *(undefined4 *)(puVar5 + 7) = *(undefined4 *)(param_1[1] + 0xa0);
    uVar1 = *(undefined4 *)(puVar5 + 7);
    cVar2 = FUN_18000da00(param_1[1]);
    local_res10 = (byte *)FUN_1800104d0((longlong)puVar5,pbVar3,cVar2,param_3);
    if (local_res10 == (byte *)0x0) break;
    pcVar6 = (char *)FUN_180010490((longlong)puVar5);
    lVar7 = FUN_1800109a0((longlong)param_1,pcVar6,(char *)0x0);
    if (lVar7 != 0) break;
    if (local_18 == (undefined8 *)0x0) {
      param_1[0xe] = (longlong)puVar5;
      local_18 = puVar5;
    }
    else {
      local_18[8] = puVar5;
      local_18 = puVar5;
    }
  }
  FUN_180010ea0(puVar5);
  FUN_18000d8b0(param_1);
  FUN_180011cb0(param_1[1],7,uVar1,"XMLElement name=%s");
  return (byte *)0x0;
}

