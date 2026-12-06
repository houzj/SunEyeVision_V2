
ulonglong FUN_180711650(longlong param_1,undefined8 *param_2)

{
  char *pcVar1;
  int iVar2;
  uint uVar3;
  byte *pbVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  byte bVar8;
  int iVar9;
  
code_r0x000180711665:
  do {
    pbVar4 = (byte *)*param_2;
    uVar7 = 0;
    if ((byte *)param_2[1] <= pbVar4) {
code_r0x000180711683:
      uVar3 = FUN_1806f7cc0(param_2,uVar7);
      uVar7 = (ulonglong)uVar3;
      *(uint *)(param_2 + 4) = uVar3;
      uVar3 = uVar3 - 1;
      pbVar4 = (byte *)(ulonglong)CONCAT31((int3)(uVar3 >> 8),uVar3 < 0x7f);
      if (uVar3 < 0x7f) goto code_r0x00018071169e;
      goto code_r0x0001807116b8;
    }
    bVar8 = *pbVar4;
    uVar7 = (ulonglong)bVar8;
    if ((char)bVar8 < '\x01') goto code_r0x000180711683;
    pbVar4 = pbVar4 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar8;
    *param_2 = pbVar4;
code_r0x00018071169e:
    iVar9 = (int)uVar7;
    iVar2 = (int)(uVar7 >> 3);
    if (iVar2 == 1) {
      if (iVar9 != 10) goto code_r0x0001807116b8;
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
        FUN_180571410(param_1 + 0x18);
      }
      uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
      if ((char)uVar7 == '\0') goto code_r0x000180711800;
      pcVar1 = (char *)*param_2;
      if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == '\x10')) {
        *param_2 = pcVar1 + 1;
code_r0x00018071173c:
        pbVar4 = (byte *)*param_2;
        bVar8 = 0;
        if (pbVar4 < (byte *)param_2[1]) {
          bVar8 = *pbVar4;
          uVar3 = (uint)bVar8;
          if (0x7f < bVar8) goto code_r0x00018071175a;
          *param_2 = pbVar4 + 1;
        }
        else {
code_r0x00018071175a:
          uVar7 = FUN_1806f7de0(param_2,bVar8);
          uVar3 = (uint)uVar7;
          if ((longlong)uVar7 < 0) goto code_r0x000180711800;
        }
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        *(uint *)(param_1 + 0x28) = uVar3;
        pcVar1 = (char *)*param_2;
        if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == '\x1a')) {
          *param_2 = pcVar1 + 1;
code_r0x000180711793:
          uVar6 = FUN_1806e3d50(param_1);
          uVar7 = FUN_1807062f0(param_2,uVar6);
          if ((char)uVar7 == '\0') goto code_r0x000180711800;
          pbVar4 = (byte *)param_2[1];
          if (((byte *)*param_2 == pbVar4) &&
             ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
              (pbVar4 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
              *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
            *(undefined4 *)(param_2 + 4) = 0;
            *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x0001807117d4:
            return CONCAT71((int7)((ulonglong)pbVar4 >> 8),1);
          }
        }
      }
      goto code_r0x000180711665;
    }
    if (iVar2 == 2) {
      if (iVar9 == 0x10) goto code_r0x00018071173c;
    }
    else if ((iVar2 == 3) && (iVar9 == 0x1a)) goto code_r0x000180711793;
code_r0x0001807116b8:
    if (((int)uVar7 == 0) || (pbVar4 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar4 == '\x04')
       ) goto code_r0x0001807117d4;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar5 = FUN_180571530();
    }
    else {
      uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar7 = FUN_1806f41f0(param_2,uVar7,uVar5);
    if ((char)uVar7 == '\0') {
code_r0x000180711800:
      return uVar7 & 0xffffffffffffff00;
    }
  } while( true );
}

