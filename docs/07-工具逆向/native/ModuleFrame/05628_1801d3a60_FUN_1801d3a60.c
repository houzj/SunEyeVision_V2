
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d3a60(int *param_1,longlong *param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 *param_5)

{
  int iVar1;
  undefined1 *puVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  longlong **local_b0;
  undefined4 local_a8;
  longlong local_a0 [2];
  undefined8 local_90;
  longlong *local_88;
  undefined8 local_80;
  int local_78;
  undefined2 local_74;
  undefined1 local_70;
  undefined7 uStack_6f;
  ulonglong local_60;
  ulonglong local_58;
  int local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  local_a8 = 0;
  param_5[2] = 0;
  if (0xf < (ulonglong)param_5[3]) {
    param_5 = (undefined8 *)*param_5;
  }
  *(undefined1 *)param_5 = 0;
  FUN_1801d8fe0(local_a0);
  iVar1 = *param_1;
  local_88 = local_a0;
  local_80 = 0;
  local_78 = 0;
  local_74 = 1;
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  FUN_180006300(&local_70,&DAT_18021cf35,0);
  uVar4 = (ulonglong)(iVar1 * 2);
  local_50 = iVar1;
  if (local_60 < uVar4) {
    FUN_18003b480(&local_70,uVar4 - local_60,0x20);
  }
  else {
    puVar2 = &local_70;
    if (0xf < local_58) {
      puVar2 = (undefined1 *)CONCAT71(uStack_6f,local_70);
    }
    local_60 = uVar4;
    puVar2[uVar4] = 0;
  }
  uVar3 = (**(code **)(*param_2 + 0xa8))(param_2);
  local_b0 = &local_88;
  local_b8 = param_4;
  FUN_1801d3350(param_1,param_2,uVar3,param_3);
  if ((local_74._1_1_ == '\0') && (0 < local_78)) {
    (**(code **)(*local_88 + 0x10))();
  }
  if (0xf < local_58) {
    operator_delete((void *)CONCAT71(uStack_6f,local_70));
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  FUN_1801d9020(local_a0);
  return;
}

