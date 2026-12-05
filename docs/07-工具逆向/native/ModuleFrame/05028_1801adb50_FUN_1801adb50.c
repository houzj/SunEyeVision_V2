
undefined8 * FUN_1801adb50(longlong *param_1,undefined8 *param_2,int *param_3)

{
  undefined8 *puVar1;
  longlong *plVar2;
  undefined8 uVar3;
  longlong *_Memory;
  int *piVar4;
  ulonglong uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  undefined1 local_f8 [4];
  undefined4 local_f4;
  int local_e8;
  int iStack_e4;
  undefined8 uStack_e0;
  int local_d8;
  int iStack_d4;
  int iStack_d0;
  int iStack_cc;
  undefined8 local_c8;
  undefined8 *puStack_c0;
  int local_b8;
  int iStack_b4;
  int iStack_b0;
  int iStack_ac;
  undefined8 local_a8;
  undefined8 uStack_a0;
  int local_98;
  int iStack_94;
  int iStack_90;
  int iStack_8c;
  int local_88;
  int iStack_84;
  int iStack_80;
  int iStack_7c;
  undefined8 local_78;
  int local_70 [2];
  undefined8 local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  
  local_78 = 0xfffffffffffffffe;
  local_f4 = 0;
  if (*param_1 == 0) {
    if (*param_3 == 1) {
      puVar7 = *(undefined8 **)(*(longlong *)(param_3 + 10) + 0x20);
    }
    else {
      puVar7 = *(undefined8 **)(*(longlong *)(param_3 + 2) + 0x10);
    }
    if (puVar7 != (undefined8 *)0x0) {
      if ((*(int *)(puVar7 + 1) == 9) &&
         (puVar1 = (undefined8 *)*puVar7, puVar1 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)puVar1[3]) {
          operator_delete((void *)*puVar1);
        }
        puVar1[3] = 0xf;
        puVar1[2] = 0;
        *(undefined1 *)puVar1 = 0;
        operator_delete(puVar1);
      }
      operator_delete(puVar7);
    }
  }
  if (*param_3 == 1) {
    puStack_c0 = *(undefined8 **)(param_3 + 10);
    *(undefined8 *)(param_3 + 10) = *puStack_c0;
    local_e8 = 1;
    uStack_e0 = 0;
    local_c8 = 0;
    piVar4 = &local_e8;
  }
  else {
    local_b8 = param_3[2];
    iStack_b4 = param_3[3];
    iStack_b0 = param_3[4];
    iStack_ac = param_3[5];
    local_e8 = param_3[6];
    iStack_e4 = param_3[7];
    uStack_e0 = *(undefined8 *)(param_3 + 8);
    FUN_1801a89c0();
    local_70[0] = 2;
    local_68 = CONCAT44(iStack_b4,local_b8);
    uStack_60 = CONCAT44(iStack_ac,iStack_b0);
    local_58 = CONCAT44(iStack_e4,local_e8);
    uStack_50 = uStack_e0;
    local_48 = 0;
    piVar4 = local_70;
  }
  uStack_a0 = *(undefined8 *)(piVar4 + 2);
  local_a8 = *(undefined8 *)piVar4;
  uVar3 = uStack_a0;
  local_d8 = piVar4[6];
  iStack_d4 = piVar4[7];
  local_98 = piVar4[4];
  iStack_94 = piVar4[5];
  iStack_90 = local_d8;
  iStack_8c = iStack_d4;
  iStack_d0 = piVar4[8];
  iStack_cc = piVar4[9];
  iStack_80 = piVar4[10];
  iStack_7c = piVar4[0xb];
  _Memory = *(longlong **)(piVar4 + 10);
  local_88 = iStack_d0;
  iStack_84 = iStack_cc;
  if (*(char *)((longlong)param_1 + 0xc) == '\0') {
    uStack_a0._4_4_ = (undefined4)((ulonglong)uStack_a0 >> 0x20);
    local_e8 = (int)uStack_a0;
    iStack_e4 = uStack_a0._4_4_;
    uStack_e0 = *(undefined8 *)(piVar4 + 4);
    uStack_a0 = uVar3;
    FUN_1801ae240(param_1[2],&local_e8);
  }
  else {
    plVar2 = (longlong *)param_1[2];
    uVar5 = FUN_1801a8c00(local_f8,_Memory + 2);
    uVar5 = uVar5 & plVar2[7];
    if ((ulonglong)plVar2[8] <= uVar5) {
      uVar5 = uVar5 + (-1 - ((ulonglong)plVar2[7] >> 1));
    }
    plVar6 = (longlong *)(plVar2[3] + uVar5 * 0x10);
    if ((longlong *)plVar6[1] == _Memory) {
      if ((longlong *)*plVar6 == _Memory) {
        *plVar6 = *plVar2;
        *(longlong *)(plVar2[3] + 8 + uVar5 * 0x10) = *plVar2;
      }
      else {
        plVar6[1] = _Memory[1];
      }
    }
    else if ((longlong *)*plVar6 == _Memory) {
      *plVar6 = *_Memory;
    }
    *(longlong *)_Memory[1] = *_Memory;
    *(longlong *)(*_Memory + 8) = _Memory[1];
    plVar2[1] = plVar2[1] + -1;
    if (((int)_Memory[3] == 9) && (puVar7 = (undefined8 *)_Memory[2], puVar7 != (undefined8 *)0x0))
    {
      if (0xf < (ulonglong)puVar7[3]) {
        operator_delete((void *)*puVar7);
      }
      puVar7[3] = 0xf;
      puVar7[2] = 0;
      *(undefined1 *)puVar7 = 0;
      operator_delete(puVar7);
    }
    if (plVar2[2] == 0) {
      free(_Memory);
    }
  }
  uVar3 = *(undefined8 *)(param_3 + 2);
  *param_2 = *(undefined8 *)param_3;
  param_2[1] = uVar3;
  uVar3 = *(undefined8 *)(param_3 + 6);
  param_2[2] = *(undefined8 *)(param_3 + 4);
  param_2[3] = uVar3;
  uVar3 = *(undefined8 *)(param_3 + 10);
  param_2[4] = *(undefined8 *)(param_3 + 8);
  param_2[5] = uVar3;
  return param_2;
}

