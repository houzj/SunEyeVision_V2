
ulonglong FUN_1800094f0(longlong param_1,int *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  int iVar8;
  undefined4 local_res10 [2];
  undefined4 local_res18 [2];
  undefined4 local_res20 [2];
  
  do {
    do {
      do {
        while( true ) {
          pbVar5 = *(byte **)param_2;
          uVar7 = 0;
          if (pbVar5 < *(byte **)(param_2 + 2)) break;
LAB_18000951e:
          uVar4 = FUN_1801a6440(param_2,uVar7);
          uVar7 = (ulonglong)uVar4;
          param_2[8] = uVar4;
          uVar4 = uVar4 - 1;
          pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
          if (uVar4 < 0x7f) goto LAB_180009539;
LAB_180009553:
          if (((int)uVar7 == 0) ||
             (pbVar5 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
          goto LAB_1800096c6;
          if ((*(byte *)(param_1 + 8) & 1) == 0) {
            uVar6 = FUN_180001be0();
          }
          else {
            uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
          }
          uVar7 = FUN_1801a2980(param_2,uVar7,uVar6);
          if ((char)uVar7 == '\0') {
LAB_1800096ea:
            return uVar7 & 0xffffffffffffff00;
          }
        }
        bVar1 = *pbVar5;
        uVar7 = (ulonglong)bVar1;
        if ((char)bVar1 < '\x01') goto LAB_18000951e;
        pbVar5 = pbVar5 + 1;
        param_2[8] = (uint)bVar1;
        *(byte **)param_2 = pbVar5;
LAB_180009539:
        iVar8 = (int)uVar7;
        iVar3 = (int)(uVar7 >> 3);
        if (iVar3 != 1) {
          if (iVar3 == 2) {
            if (iVar8 == 0x15) goto LAB_1800095f2;
          }
          else if ((iVar3 == 3) && (iVar8 == 0x1d)) goto LAB_180009657;
          goto LAB_180009553;
        }
        if (iVar8 != 0xd) goto LAB_180009553;
        if (param_2[2] - *param_2 < 4) {
          uVar7 = FUN_1801a6250(param_2,local_res10);
          if ((char)uVar7 == '\0') goto LAB_1800096ea;
        }
        else {
          local_res10[0] = **(undefined4 **)param_2;
          *(undefined4 **)param_2 = *(undefined4 **)param_2 + 1;
        }
        *(undefined4 *)(param_1 + 0x18) = local_res10[0];
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
        pcVar2 = *(char **)param_2;
      } while ((*(char **)(param_2 + 2) <= pcVar2) || (*pcVar2 != '\x15'));
      *(char **)param_2 = pcVar2 + 1;
LAB_1800095f2:
      if (param_2[2] - *param_2 < 4) {
        uVar7 = FUN_1801a6250(param_2,local_res18);
        if ((char)uVar7 == '\0') goto LAB_1800096ea;
      }
      else {
        local_res18[0] = **(undefined4 **)param_2;
        *(undefined4 **)param_2 = *(undefined4 **)param_2 + 1;
      }
      *(undefined4 *)(param_1 + 0x1c) = local_res18[0];
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      pcVar2 = *(char **)param_2;
    } while ((*(char **)(param_2 + 2) <= pcVar2) || (*pcVar2 != '\x1d'));
    *(char **)param_2 = pcVar2 + 1;
LAB_180009657:
    if (param_2[2] - *param_2 < 4) {
      uVar7 = FUN_1801a6250(param_2,local_res20);
      if ((char)uVar7 == '\0') goto LAB_1800096ea;
    }
    else {
      local_res20[0] = **(undefined4 **)param_2;
      *(undefined4 **)param_2 = *(undefined4 **)param_2 + 1;
    }
    *(undefined4 *)(param_1 + 0x20) = local_res20[0];
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
    pbVar5 = *(byte **)(param_2 + 2);
  } while ((*(byte **)param_2 != pbVar5) ||
          ((param_2[0xb] == 0 &&
           (pbVar5 = (byte *)(ulonglong)(uint)param_2[10], param_2[6] != param_2[10]))));
  param_2[8] = 0;
  *(undefined1 *)(param_2 + 9) = 1;
LAB_1800096c6:
  return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
}

