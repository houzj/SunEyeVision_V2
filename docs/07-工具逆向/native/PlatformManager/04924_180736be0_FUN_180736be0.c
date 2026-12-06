
int FUN_180736be0(longlong *param_1,undefined4 *param_2,undefined4 *param_3,int param_4,
                 longlong param_5)

{
  byte bVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  byte bVar4;
  int iVar5;
  uint uVar6;
  longlong *plVar7;
  longlong lVar8;
  longlong lVar9;
  undefined4 auStackX_8 [2];
  uint auStack_38 [2];
  longlong lStack_30;
  byte abStack_28 [16];
  
  if ((param_1 == (longlong *)0x0) || (param_1[0x12] == 0)) {
    return -0x66;
  }
  if (param_1[0x22] != 0) {
    FUN_180736960();
  }
  iVar5 = FUN_180735ae0(param_1,auStack_38,&lStack_30,auStackX_8);
  if (iVar5 != 0) {
    return -0x67;
  }
  plVar7 = (longlong *)malloc(0x120);
  if (plVar7 == (longlong *)0x0) {
    return -0x68;
  }
  lVar8 = malloc(0x4000);
  lVar9 = 0;
  plVar7[0xe] = lStack_30;
  plVar7[0x10] = 0;
  *plVar7 = lVar8;
  *(int *)(plVar7 + 0x23) = param_4;
  *(undefined4 *)(plVar7 + 0xf) = auStackX_8[0];
  if (lVar8 == 0) {
    free(plVar7);
code_r0x000180736cbb:
    iVar5 = -0x68;
  }
  else {
    *(undefined4 *)(plVar7 + 0xd) = 0;
    if (param_2 != (undefined4 *)0x0) {
      *param_2 = *(undefined4 *)((longlong)param_1 + 0xbc);
    }
    if (param_3 != (undefined4 *)0x0) {
      *param_3 = 6;
      uVar6 = *(uint *)(param_1 + 0x17) & 6;
      if (uVar6 == 2) {
        *param_3 = 9;
      }
      else if (uVar6 == 4) {
        *param_3 = 2;
      }
      else if (uVar6 == 6) {
        *param_3 = 1;
      }
    }
    uVar2 = *(undefined4 *)((longlong)param_1 + 0xc4);
    *(undefined4 *)(plVar7 + 0x12) = 0;
    plVar7[0x11] = 0;
    *(undefined4 *)((longlong)plVar7 + 0x94) = uVar2;
    *(undefined4 *)(plVar7 + 0x21) = *(undefined4 *)((longlong)param_1 + 0xbc);
    plVar7[0x20] = param_1[0xc];
    lVar8 = param_1[1];
    plVar7[0x15] = *param_1;
    plVar7[0x16] = lVar8;
    lVar8 = param_1[3];
    plVar7[0x17] = param_1[2];
    plVar7[0x18] = lVar8;
    lVar8 = param_1[5];
    plVar7[0x19] = param_1[4];
    plVar7[0x1a] = lVar8;
    lVar8 = param_1[7];
    plVar7[0x1b] = param_1[6];
    plVar7[0x1c] = lVar8;
    uVar2 = *(undefined4 *)((longlong)param_1 + 0x44);
    lVar8 = param_1[9];
    uVar3 = *(undefined4 *)((longlong)param_1 + 0x4c);
    *(int *)(plVar7 + 0x1d) = (int)param_1[8];
    *(undefined4 *)((longlong)plVar7 + 0xec) = uVar2;
    *(int *)(plVar7 + 0x1e) = (int)lVar8;
    *(undefined4 *)((longlong)plVar7 + 0xf4) = uVar3;
    plVar7[0x1f] = param_1[10];
    lVar8 = param_1[0xf];
    *(undefined4 *)((longlong)plVar7 + 0x24) = 0;
    plVar7[0x22] = lVar8;
    if ((*(int *)((longlong)param_1 + 0xbc) == 0xc) && (param_4 == 0)) {
      *(undefined4 *)(plVar7 + 0x23) = 1;
    }
    else if ((*(int *)((longlong)param_1 + 0xbc) == 8) && (param_4 == 0)) {
      plVar7[7] = 0;
      plVar7[8] = 0;
      plVar7[1] = 0;
      plVar7[9] = 0;
      *(undefined4 *)(plVar7 + 2) = 0;
      iVar5 = FUN_18073b530(plVar7 + 1,0xfffffff1,&UNK_180772ca4,0x58);
      if (iVar5 != 0) {
        free(plVar7);
        return iVar5;
      }
      *(undefined4 *)(plVar7 + 0xd) = 8;
    }
    plVar7[0x13] = param_1[0x19];
    plVar7[0x14] = param_1[0x1a];
    lVar8 = param_1[0x21];
    *(undefined4 *)(plVar7 + 2) = 0;
    plVar7[0xc] = (ulonglong)auStack_38[0] + 0x1e + lVar8;
    param_1[0x22] = (longlong)plVar7;
    *(undefined4 *)(param_1 + 0x23) = 0;
    if (param_5 != 0) {
      lVar8 = func_0x000180739cf0();
      param_1[0x26] = lVar8;
      FUN_180735a70(param_5,param_1 + 0x24,lVar8);
      iVar5 = func_0x00018073b8f0(param_1,param_1[0xc],
                                  *(longlong *)(param_1[0x22] + 0x110) +
                                  *(longlong *)(param_1[0x22] + 0x60),0);
      if ((iVar5 != 0) ||
         (uVar6 = (*(code *)param_1[1])(param_1[7],param_1[0xc],abStack_28,0xc), uVar6 < 0xc))
      goto code_r0x000180736cbb;
      do {
        lVar8 = param_1[0x26];
        bVar4 = func_0x000180735a50(param_1 + 0x24,lVar8);
        bVar1 = abStack_28[lVar9];
        abStack_28[lVar9] = bVar4 ^ bVar1;
        FUN_1807376b0(param_1 + 0x24,lVar8,(int)(char)(bVar4 ^ bVar1));
        lVar9 = lVar9 + 1;
      } while (lVar9 < 0xc);
      *(longlong *)(param_1[0x22] + 0x60) = *(longlong *)(param_1[0x22] + 0x60) + 0xc;
      *(undefined4 *)(param_1 + 0x23) = 1;
    }
    iVar5 = 0;
  }
  return iVar5;
}

