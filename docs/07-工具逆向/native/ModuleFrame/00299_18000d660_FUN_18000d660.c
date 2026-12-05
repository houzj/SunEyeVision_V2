
ulonglong FUN_18000d660(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  longlong lVar4;
  uint uVar5;
  byte *pbVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  int iVar9;
  
  do {
    do {
      do {
        do {
          while( true ) {
            pbVar6 = (byte *)*param_2;
            uVar8 = 0;
            if (pbVar6 < (byte *)param_2[1]) break;
LAB_18000d693:
            uVar5 = FUN_1801a6440(param_2,uVar8);
            uVar8 = (ulonglong)uVar5;
            *(uint *)(param_2 + 4) = uVar5;
            uVar5 = uVar5 - 1;
            pbVar6 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
            if (uVar5 < 0x7f) goto LAB_18000d6ae;
LAB_18000d6cc:
            if (((int)uVar8 == 0) ||
               (pbVar6 = (byte *)(uVar8 & 0xffffffffffffff07), (char)pbVar6 == '\x04'))
            goto LAB_18000d885;
            if ((*(byte *)(param_1 + 8) & 1) == 0) {
              uVar7 = FUN_180001be0();
            }
            else {
              uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
            }
            uVar8 = FUN_1801a2980(param_2,uVar8,uVar7);
            if ((char)uVar8 == '\0') {
LAB_18000d8b1:
              return uVar8 & 0xffffffffffffff00;
            }
          }
          bVar1 = *pbVar6;
          uVar8 = (ulonglong)bVar1;
          if ((char)bVar1 < '\x01') goto LAB_18000d693;
          pbVar6 = pbVar6 + 1;
          *(uint *)(param_2 + 4) = (uint)bVar1;
          *param_2 = pbVar6;
LAB_18000d6ae:
          iVar9 = (int)uVar8;
          iVar3 = (int)(uVar8 >> 3);
          if (iVar3 != 1) {
            if (iVar3 == 2) {
              if (iVar9 == 0x10) goto LAB_18000d771;
            }
            else if (iVar3 == 3) {
              if (iVar9 == 0x18) goto LAB_18000d7d1;
            }
            else if ((iVar3 == 4) && (iVar9 == 0x22)) goto LAB_18000d831;
            goto LAB_18000d6cc;
          }
          if (iVar9 != 8) goto LAB_18000d6cc;
          pbVar6 = (byte *)*param_2;
          uVar8 = 0;
          if ((pbVar6 < (byte *)param_2[1]) && (uVar8 = (ulonglong)*pbVar6, *pbVar6 < 0x80)) {
            *param_2 = pbVar6 + 1;
          }
          else {
            uVar8 = FUN_1801a6560(param_2,uVar8);
            if ((longlong)uVar8 < 0) goto LAB_18000d8b1;
          }
          *(uint *)(param_1 + 0x18) = (uint)(uVar8 >> 1) & 0x7fffffff ^ -((uint)uVar8 & 1);
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
          pcVar2 = (char *)*param_2;
        } while (((char *)param_2[1] <= pcVar2) || (*pcVar2 != '\x10'));
        *param_2 = pcVar2 + 1;
LAB_18000d771:
        pbVar6 = (byte *)*param_2;
        uVar8 = 0;
        if ((pbVar6 < (byte *)param_2[1]) && (uVar8 = (ulonglong)*pbVar6, *pbVar6 < 0x80)) {
          *param_2 = pbVar6 + 1;
        }
        else {
          uVar8 = FUN_1801a6560(param_2,uVar8);
          if ((longlong)uVar8 < 0) goto LAB_18000d8b1;
        }
        *(uint *)(param_1 + 0x1c) = (uint)(uVar8 >> 1) & 0x7fffffff ^ -((uint)uVar8 & 1);
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        pcVar2 = (char *)*param_2;
      } while (((char *)param_2[1] <= pcVar2) || (*pcVar2 != '\x18'));
      *param_2 = pcVar2 + 1;
LAB_18000d7d1:
      pbVar6 = (byte *)*param_2;
      uVar8 = 0;
      if ((pbVar6 < (byte *)param_2[1]) && (uVar8 = (ulonglong)*pbVar6, *pbVar6 < 0x80)) {
        *param_2 = pbVar6 + 1;
      }
      else {
        uVar8 = FUN_1801a6560(param_2,uVar8);
        if ((longlong)uVar8 < 0) goto LAB_18000d8b1;
      }
      *(uint *)(param_1 + 0x28) = (uint)(uVar8 >> 1) & 0x7fffffff ^ -((uint)uVar8 & 1);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      pcVar2 = (char *)*param_2;
    } while (((char *)param_2[1] <= pcVar2) || (*pcVar2 != '\"'));
    *param_2 = pcVar2 + 1;
LAB_18000d831:
    lVar4 = DAT_1802b15e8;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
    if (*(longlong *)(param_1 + 0x20) == lVar4) {
      FUN_180001ac0(param_1 + 0x20);
    }
    uVar8 = FUN_18019dfe0(param_2);
    if ((char)uVar8 == '\0') goto LAB_18000d8b1;
    pbVar6 = (byte *)param_2[1];
  } while (((byte *)*param_2 != pbVar6) ||
          ((*(int *)((longlong)param_2 + 0x2c) == 0 &&
           (pbVar6 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
           *(uint *)(param_2 + 3) != *(uint *)(param_2 + 5)))));
  *(undefined4 *)(param_2 + 4) = 0;
  *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_18000d885:
  return CONCAT71((int7)((ulonglong)pbVar6 >> 8),1);
}

