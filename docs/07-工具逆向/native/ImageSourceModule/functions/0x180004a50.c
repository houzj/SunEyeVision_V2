// rea decompile_all
// name: FUN_180004a50
// address: 0x180004a50
// body: available
// range: 0x180004a50-0x180004cf1 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


byte * FUN_180004a50(longlong *param_1,byte *param_2,int *param_3)

{
  byte bVar1;
  undefined4 uVar2;
  longlong *plVar3;
  int iVar4;
  undefined8 *puVar5;
  char *_Str2;
  char *_Str1;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  
  puVar8 = (undefined8 *)0x0;
  if (param_2 != (byte *)0x0) {
    while( true ) {
      while ((((uint)(int)(char)*param_2 >> 7 & 1) == 0 &&
             (iVar4 = isspace((uint)*param_2), iVar4 != 0))) {
        if ((param_3 != (int *)0x0) && (*param_2 == 10)) {
          *param_3 = *param_3 + 1;
        }
        param_2 = param_2 + 1;
      }
      bVar1 = *param_2;
      if (bVar1 == 0) {
        lVar6 = (**(code **)(*param_1 + 0x30))(param_1);
        if (lVar6 == 0) {
          FUN_180003340((uint *)(param_1 + 3));
        }
        FUN_180005640(param_1[1],6,(int)param_1[6],"XMLElement name=%s");
        return (byte *)0x0;
      }
      if ((((bVar1 < 0x80) && (iVar4 = isalpha((uint)bVar1), iVar4 == 0)) && (bVar1 != 0x3a)) &&
         (bVar1 != 0x5f)) {
        if (*param_2 == 0x3e) {
          return param_2 + 1;
        }
        if ((*param_2 == 0x2f) && (param_2[1] == 0x3e)) {
          *(undefined4 *)(param_1 + 0xd) = 1;
          return param_2 + 2;
        }
        FUN_180005640(param_1[1],6,(int)param_1[6],(char *)0x0);
        return (byte *)0x0;
      }
      puVar5 = (undefined8 *)(**(code **)(*(longlong *)(param_1[1] + 0x188) + 0x10))();
      puVar7 = (undefined8 *)0x0;
      if (puVar5 != (undefined8 *)0x0) {
        *puVar5 = tinyxml2::XMLAttribute::vftable;
        *(undefined4 *)(puVar5 + 1) = 0;
        puVar5[2] = 0;
        puVar5[3] = 0;
        *(undefined4 *)(puVar5 + 4) = 0;
        puVar5[5] = 0;
        puVar5[6] = 0;
        *(undefined4 *)(puVar5 + 7) = 0;
        puVar5[8] = 0;
        puVar5[9] = 0;
        puVar7 = puVar5;
      }
      lVar6 = param_1[1];
      puVar7[9] = (longlong *)(lVar6 + 0x188);
      (**(code **)(*(longlong *)(lVar6 + 0x188) + 0x20))();
      uVar2 = *(undefined4 *)(param_1[1] + 0xa0);
      *(undefined4 *)(puVar7 + 7) = uVar2;
      param_2 = (byte *)FUN_180004760((longlong)puVar7,param_2,*(char *)(param_1[1] + 0x69),param_3)
      ;
      if (param_2 == (byte *)0x0) break;
      _Str2 = (char *)FUN_180003340((uint *)(puVar7 + 1));
      for (lVar6 = param_1[0xe]; lVar6 != 0; lVar6 = *(longlong *)(lVar6 + 0x40)) {
        _Str1 = (char *)FUN_180003340((uint *)(lVar6 + 8));
        if ((_Str1 == _Str2) || (iVar4 = strncmp(_Str1,_Str2,0x7fffffff), iVar4 == 0)) {
          if ((lVar6 != 0) && (lVar6 = FUN_180003340((uint *)(lVar6 + 0x20)), lVar6 != 0))
          goto LAB_180004c54;
          break;
        }
      }
      if (puVar8 == (undefined8 *)0x0) {
        param_1[0xe] = (longlong)puVar7;
        puVar8 = puVar7;
      }
      else {
        puVar8[8] = puVar7;
        puVar8 = puVar7;
      }
    }
LAB_180004c54:
    plVar3 = (longlong *)puVar7[9];
    (**(code **)*puVar7)(puVar7,0);
    (**(code **)(*plVar3 + 0x18))(plVar3,puVar7);
    lVar6 = (**(code **)(*param_1 + 0x30))(param_1);
    if (lVar6 == 0) {
      FUN_180003340((uint *)(param_1 + 3));
    }
    FUN_180005640(param_1[1],7,uVar2,"XMLElement name=%s");
  }
  return (byte *)0x0;
}

