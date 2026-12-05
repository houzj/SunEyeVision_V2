
ulonglong FUN_180008570(longlong param_1,longlong *param_2)

{
  char *pcVar1;
  int iVar2;
  longlong lVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  byte bVar8;
  int iVar9;
  
  do {
    do {
      do {
        while( true ) {
          pbVar5 = (byte *)*param_2;
          uVar7 = 0;
          if (pbVar5 < (byte *)param_2[1]) break;
LAB_1800085a3:
          uVar4 = FUN_1801a6440(param_2,uVar7);
          uVar7 = (ulonglong)uVar4;
          *(uint *)(param_2 + 4) = uVar4;
          uVar4 = uVar4 - 1;
          pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
          if (uVar4 < 0x7f) goto LAB_1800085be;
LAB_1800085d8:
          if (((int)uVar7 == 0) ||
             (pbVar5 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
          goto LAB_180008718;
          if ((*(byte *)(param_1 + 8) & 1) == 0) {
            uVar6 = FUN_180001be0();
          }
          else {
            uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
          }
          uVar7 = FUN_1801a2980(param_2,uVar7,uVar6);
          if ((char)uVar7 == '\0') {
LAB_180008744:
            return uVar7 & 0xffffffffffffff00;
          }
        }
        bVar8 = *pbVar5;
        uVar7 = (ulonglong)bVar8;
        if ((char)bVar8 < '\x01') goto LAB_1800085a3;
        pbVar5 = pbVar5 + 1;
        *(uint *)(param_2 + 4) = (uint)bVar8;
        *param_2 = (longlong)pbVar5;
LAB_1800085be:
        iVar9 = (int)uVar7;
        iVar2 = (int)(uVar7 >> 3);
        if (iVar2 != 1) {
          if (iVar2 == 2) {
            if (iVar9 == 0x12) goto LAB_180008672;
          }
          else if ((iVar2 == 3) && (iVar9 == 0x18)) goto LAB_1800086bc;
          goto LAB_1800085d8;
        }
        if (iVar9 != 8) goto LAB_1800085d8;
        pbVar5 = (byte *)*param_2;
        uVar7 = 0;
        if ((pbVar5 < (byte *)param_2[1]) && (uVar7 = (ulonglong)*pbVar5, *pbVar5 < 0x80)) {
          *param_2 = (longlong)(pbVar5 + 1);
        }
        else {
          uVar7 = FUN_1801a6560(param_2,uVar7);
          if ((longlong)uVar7 < 0) goto LAB_180008744;
        }
        *(uint *)(param_1 + 0x20) = (uint)(uVar7 >> 1) & 0x7fffffff ^ -((uint)uVar7 & 1);
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
        pcVar1 = (char *)*param_2;
      } while (((char *)param_2[1] <= pcVar1) || (*pcVar1 != '\x12'));
      *param_2 = (longlong)(pcVar1 + 1);
LAB_180008672:
      lVar3 = DAT_1802b15e8;
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      if (*(longlong *)(param_1 + 0x18) == lVar3) {
        FUN_180001ac0(param_1 + 0x18);
      }
      uVar7 = FUN_18019dfe0(param_2);
      if ((char)uVar7 == '\0') goto LAB_180008744;
      pcVar1 = (char *)*param_2;
    } while (((char *)param_2[1] <= pcVar1) || (*pcVar1 != '\x18'));
    *param_2 = (longlong)(pcVar1 + 1);
LAB_1800086bc:
    bVar8 = 0;
    if ((byte *)*param_2 < (byte *)param_2[1]) {
      bVar8 = *(byte *)*param_2;
      if (0x7f < bVar8) goto LAB_1800086da;
      *(uint *)(param_1 + 0x24) = (uint)bVar8;
      *param_2 = *param_2 + 1;
    }
    else {
LAB_1800086da:
      uVar7 = FUN_1801a6560(param_2,bVar8);
      *(int *)(param_1 + 0x24) = (int)uVar7;
      if ((longlong)uVar7 < 0) goto LAB_180008744;
    }
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
    pbVar5 = (byte *)param_2[1];
  } while (((byte *)*param_2 != pbVar5) ||
          ((*(int *)((longlong)param_2 + 0x2c) == 0 &&
           (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
           *(uint *)(param_2 + 3) != *(uint *)(param_2 + 5)))));
  *(undefined4 *)(param_2 + 4) = 0;
  *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_180008718:
  return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
}

