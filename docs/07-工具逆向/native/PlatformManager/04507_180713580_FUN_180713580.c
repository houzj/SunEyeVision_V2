
ulonglong FUN_180713580(longlong param_1,undefined8 *param_2)

{
  char *pcVar1;
  int iVar2;
  uint uVar3;
  byte *pbVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  byte bVar7;
  int iVar8;
  
code_r0x000180713595:
  do {
    pbVar4 = (byte *)*param_2;
    uVar6 = 0;
    if ((byte *)param_2[1] <= pbVar4) {
code_r0x0001807135b3:
      uVar3 = FUN_1806f7cc0(param_2,uVar6);
      uVar6 = (ulonglong)uVar3;
      *(uint *)(param_2 + 4) = uVar3;
      uVar3 = uVar3 - 1;
      pbVar4 = (byte *)(ulonglong)CONCAT31((int3)(uVar3 >> 8),uVar3 < 0x7f);
      if (uVar3 < 0x7f) goto code_r0x0001807135ce;
      goto code_r0x0001807135ec;
    }
    bVar7 = *pbVar4;
    uVar6 = (ulonglong)bVar7;
    if ((char)bVar7 < '\x01') goto code_r0x0001807135b3;
    pbVar4 = pbVar4 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar7;
    *param_2 = pbVar4;
code_r0x0001807135ce:
    iVar8 = (int)uVar6;
    iVar2 = (int)(uVar6 >> 3);
    if (iVar2 == 1) {
      if (iVar8 == 10) {
        uVar6 = FUN_180706770(param_2,param_1 + 0x18);
      }
      else {
        if (iVar8 != 8) goto code_r0x0001807135ec;
        uVar6 = FUN_180706860(1,10,param_2,param_1 + 0x18);
      }
      if ((char)uVar6 == '\0') goto code_r0x0001807137a8;
      pcVar1 = (char *)*param_2;
      if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == '\x12')) {
        *param_2 = pcVar1 + 1;
code_r0x00018071367a:
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        if (*(longlong *)(param_1 + 0x30) == lRam000000018085ce30) {
          FUN_180571410(param_1 + 0x30);
        }
        uVar6 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x30));
        if ((char)uVar6 == '\0') goto code_r0x0001807137a8;
        pcVar1 = (char *)*param_2;
        if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == '\x18')) {
          *param_2 = pcVar1 + 1;
code_r0x0001807136c4:
          pbVar4 = (byte *)*param_2;
          bVar7 = 0;
          if (pbVar4 < (byte *)param_2[1]) {
            bVar7 = *pbVar4;
            uVar6 = (ulonglong)bVar7;
            if (0x7f < bVar7) goto code_r0x0001807136e2;
            *param_2 = pbVar4 + 1;
          }
          else {
code_r0x0001807136e2:
            uVar6 = FUN_1806f7de0(param_2,bVar7);
            if ((longlong)uVar6 < 0) goto code_r0x0001807137a8;
          }
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
          *(int *)(param_1 + 0x38) = (int)uVar6;
          pcVar1 = (char *)*param_2;
          if ((pcVar1 < (char *)param_2[1]) && (*pcVar1 == ' ')) {
            *param_2 = pcVar1 + 1;
code_r0x00018071371b:
            pbVar4 = (byte *)*param_2;
            bVar7 = 0;
            if (pbVar4 < (byte *)param_2[1]) {
              bVar7 = *pbVar4;
              uVar3 = (uint)bVar7;
              if (0x7f < bVar7) goto code_r0x000180713739;
              *param_2 = pbVar4 + 1;
            }
            else {
code_r0x000180713739:
              uVar6 = FUN_1806f7de0(param_2,bVar7);
              uVar3 = (uint)uVar6;
              if ((longlong)uVar6 < 0) goto code_r0x0001807137a8;
            }
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
            *(uint *)(param_1 + 0x3c) = uVar3;
            pbVar4 = (byte *)param_2[1];
            if (((byte *)*param_2 == pbVar4) &&
               ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                (pbVar4 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
                *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
              *(undefined4 *)(param_2 + 4) = 0;
              *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x00018071377c:
              return CONCAT71((int7)((ulonglong)pbVar4 >> 8),1);
            }
          }
        }
      }
      goto code_r0x000180713595;
    }
    if (iVar2 == 2) {
      if (iVar8 != 0x12) goto code_r0x0001807135ec;
      goto code_r0x00018071367a;
    }
    if (iVar2 == 3) {
      if (iVar8 != 0x18) goto code_r0x0001807135ec;
      goto code_r0x0001807136c4;
    }
    if ((iVar2 == 4) && (iVar8 == 0x20)) goto code_r0x00018071371b;
code_r0x0001807135ec:
    if (((int)uVar6 == 0) || (pbVar4 = (byte *)(uVar6 & 0xffffffffffffff07), (char)pbVar4 == '\x04')
       ) goto code_r0x00018071377c;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar5 = FUN_180571530();
    }
    else {
      uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar6 = FUN_1806f41f0(param_2,uVar6,uVar5);
    if ((char)uVar6 == '\0') {
code_r0x0001807137a8:
      return uVar6 & 0xffffffffffffff00;
    }
  } while( true );
}

