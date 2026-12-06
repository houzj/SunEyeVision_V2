// rea decompile_all
// name: FUN_18000f5a0
// address: 0x18000f5a0
// body: available
// range: 0x18000f5a0-0x18000fa26 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


byte * FUN_18000f5a0(longlong *param_1,byte *param_2,uint *param_3)

{
  bool bVar1;
  bool bVar2;
  int iVar3;
  byte *pbVar4;
  longlong lVar5;
  char *pcVar6;
  byte *local_res10;
  char local_97;
  longlong *local_90;
  undefined4 local_88;
  longlong *local_80;
  undefined4 local_78;
  longlong local_70;
  longlong *local_68;
  longlong *local_60;
  uint local_58 [6];
  longlong *local_40;
  byte *local_38;
  byte *local_30;
  byte *local_28;
  char *local_20;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  FUN_18000da70(&local_70,param_1[1]);
  bVar1 = FUN_18000da20(param_1[1]);
  local_res10 = param_2;
  if (bVar1) {
    local_28 = (byte *)0x0;
    FUN_18000daa0(&local_70);
  }
  else {
    while( true ) {
      if ((local_res10 == (byte *)0x0) || (*local_res10 == 0)) goto LAB_18000fa01;
      local_90 = (longlong *)0x0;
      pbVar4 = FUN_18000ec70(param_1[1],local_res10,&local_90);
      if (local_90 == (longlong *)0x0) goto LAB_18000fa01;
      local_88 = (undefined4)local_90[6];
      FUN_18000d1f0(local_58);
      local_res10 = (byte *)(**(code **)(*local_90 + 0x80))(local_90,pbVar4,local_58);
      if (local_res10 == (byte *)0x0) break;
      local_60 = (longlong *)(**(code **)(*local_90 + 0x48))(local_90);
      if (local_60 != (longlong *)0x0) {
        local_97 = '\0';
        lVar5 = (**(code **)(*param_1 + 0x38))(param_1);
        if (lVar5 != 0) {
          lVar5 = FUN_18000d690((longlong)param_1);
          if (lVar5 == 0) {
            local_97 = '\x01';
          }
          else {
            lVar5 = FUN_18000d690((longlong)param_1);
            if (lVar5 == 0) {
LAB_18000f7f9:
              local_78 = 0;
            }
            else {
              local_68 = (longlong *)FUN_18000d690((longlong)param_1);
              lVar5 = (**(code **)(*local_68 + 0x48))(local_68);
              if ((lVar5 == 0) || (lVar5 = FUN_18000d6a0((longlong)param_1), lVar5 == 0))
              goto LAB_18000f7f9;
              local_40 = (longlong *)FUN_18000d6a0((longlong)param_1);
              lVar5 = (**(code **)(*local_40 + 0x48))(local_40);
              if (lVar5 == 0) goto LAB_18000f7f9;
              local_78 = 1;
            }
            local_97 = (char)local_78;
          }
        }
        if (local_97 == '\0') {
          FUN_18000f130(local_60);
          FUN_180011cb0(param_1[1],0xb,local_88,"XMLDeclaration value=%s");
          FUN_18000fa30(local_90);
          FUN_18000dca0(local_58);
          goto LAB_18000fa01;
        }
      }
      local_80 = (longlong *)(**(code **)(*local_90 + 8))(local_90);
      if (local_80 != (longlong *)0x0) {
        iVar3 = FUN_18000d9f0((longlong)local_80);
        if (iVar3 == 2) {
          if (param_3 != (uint *)0x0) {
            FUN_18000dcc0((uint *)(local_80 + 3),param_3);
          }
          (**(code **)(*(longlong *)local_90[0xc] + 0x20))(local_90[0xc]);
          FUN_18000fa30(local_90);
          local_38 = local_res10;
          FUN_18000dca0(local_58);
          FUN_18000daa0(&local_70);
          return local_38;
        }
        bVar1 = false;
        bVar2 = FUN_18000d280((longlong)local_58);
        if (bVar2) {
          iVar3 = FUN_18000d9f0((longlong)local_80);
          bVar1 = iVar3 == 0;
        }
        else {
          iVar3 = FUN_18000d9f0((longlong)local_80);
          if (iVar3 == 0) {
            local_20 = (char *)FUN_18000d8b0(local_80);
            pcVar6 = (char *)FUN_18000e110(local_58);
            bVar2 = FUN_18000d600(pcVar6,local_20,0x7fffffff);
            if (!bVar2) {
              bVar1 = true;
            }
          }
          else {
            bVar1 = true;
          }
        }
        if (bVar1) {
          FUN_18000d8b0(local_80);
          FUN_180011cb0(param_1[1],0xe,local_88,"XMLElement name=%s");
          FUN_18000fa30(local_90);
          FUN_18000dca0(local_58);
          goto LAB_18000fa01;
        }
      }
      FUN_18000f320((longlong)param_1,(longlong)local_90);
      FUN_18000dca0(local_58);
    }
    FUN_18000fa30(local_90);
    bVar1 = FUN_18000da20(param_1[1]);
    if (!bVar1) {
      FUN_180011cb0(param_1[1],0xf,local_88,(char *)0x0);
    }
    FUN_18000dca0(local_58);
LAB_18000fa01:
    local_30 = (byte *)0x0;
    FUN_18000daa0(&local_70);
    local_28 = local_30;
  }
  return local_28;
}

