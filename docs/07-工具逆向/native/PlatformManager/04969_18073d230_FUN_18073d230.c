
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8
FUN_18073d230(longlong param_1,uint param_2,int param_3,int param_4,int param_5,uint param_6,
             char *param_7,int param_8)

{
  uint uVar1;
  int iVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 uVar5;
  int iVar6;
  
  iVar2 = 1;
  if (((param_7 == (char *)0x0) || (*param_7 != '1')) || (param_8 != 0x58)) {
    return 0xfffffffa;
  }
  if (param_1 == 0) {
    return 0xfffffffe;
  }
  *(undefined8 *)(param_1 + 0x20) = 0;
  if (*(longlong *)(param_1 + 0x30) == 0) {
    *(undefined8 *)(param_1 + 0x40) = 0;
    *(undefined **)(param_1 + 0x30) = &UNK_18073e430;
  }
  if (*(longlong *)(param_1 + 0x38) == 0) {
    *(undefined **)(param_1 + 0x38) = &UNK_18073e440;
  }
  if (param_2 == 0xffffffff) {
    param_2 = 6;
  }
  if (param_4 < 0) {
    param_4 = -param_4;
    iVar2 = 0;
  }
  else if (0xf < param_4) {
    iVar2 = 2;
    param_4 = param_4 + -0x10;
  }
  if (((param_5 - 1U < 9) && (param_3 == 8)) &&
     ((param_4 - 8U < 8 && ((param_2 < 10 && (param_6 < 5)))))) {
    if (param_4 == 8) {
      if (iVar2 != 1) goto DAT_18073d4a7;
      param_4 = 9;
    }
    plVar3 = (longlong *)(**(code **)(param_1 + 0x30))(*(undefined8 *)(param_1 + 0x40),1,0x1720);
    if (plVar3 != (longlong *)0x0) {
      *(longlong **)(param_1 + 0x28) = plVar3;
      *(int *)((longlong)plVar3 + 0x2c) = iVar2;
      *plVar3 = param_1;
      *(undefined4 *)(plVar3 + 1) = 0x2a;
      *(int *)(plVar3 + 9) = param_4;
      iVar6 = 1 << ((byte)param_4 & 0x1f);
      plVar3[6] = 0;
      *(int *)((longlong)plVar3 + 0x44) = iVar6;
      *(int *)(plVar3 + 0xf) = param_5 + 7;
      *(int *)((longlong)plVar3 + 0x4c) = iVar6 + -1;
      iVar2 = 1 << ((byte)(param_5 + 7) & 0x1f);
      *(int *)((longlong)plVar3 + 0x74) = iVar2;
      *(int *)((longlong)plVar3 + 0x7c) = iVar2 + -1;
      *(uint *)(plVar3 + 0x10) = (param_5 + 9U) / 3;
      lVar4 = (**(code **)(param_1 + 0x30))(*(undefined8 *)(param_1 + 0x40),iVar6,2);
      plVar3[10] = lVar4;
      lVar4 = (**(code **)(param_1 + 0x30))
                        (*(undefined8 *)(param_1 + 0x40),*(undefined4 *)((longlong)plVar3 + 0x44),2)
      ;
      plVar3[0xc] = lVar4;
      lVar4 = (**(code **)(param_1 + 0x30))
                        (*(undefined8 *)(param_1 + 0x40),*(undefined4 *)((longlong)plVar3 + 0x74),2)
      ;
      *(undefined4 *)(plVar3 + 0x2e3) = 0;
      iVar2 = 1 << ((char)param_5 + 6U & 0x1f);
      plVar3[0xd] = lVar4;
      *(int *)(plVar3 + 0x2de) = iVar2;
      lVar4 = (**(code **)(param_1 + 0x30))(*(undefined8 *)(param_1 + 0x40),iVar2,4);
      plVar3[2] = lVar4;
      uVar1 = *(uint *)(plVar3 + 0x2de);
      *(uint *)(plVar3 + 3) = uVar1 * 4;
      if ((((plVar3[10] != 0) && (plVar3[0xc] != 0)) && (plVar3[0xd] != 0)) && (lVar4 != 0)) {
        *(uint *)((longlong)plVar3 + 0xac) = param_2;
        *(uint *)(plVar3 + 0x16) = param_6;
        *(undefined1 *)((longlong)plVar3 + 0x3c) = 8;
        plVar3[0x2df] = lVar4 + (ulonglong)(uVar1 >> 1) * 2;
        plVar3[0x2dd] = lVar4 + (ulonglong)uVar1 * 3;
        uVar5 = FUN_18073d4c0(param_1);
        return uVar5;
      }
      *(undefined4 *)(plVar3 + 1) = 0x29a;
      *(undefined8 *)(param_1 + 0x20) = _UNK_1807758f0;
      FUN_18073d190(param_1);
    }
    uVar5 = 0xfffffffc;
  }
  else {
DAT_18073d4a7:
    uVar5 = 0xfffffffe;
  }
  return uVar5;
}

