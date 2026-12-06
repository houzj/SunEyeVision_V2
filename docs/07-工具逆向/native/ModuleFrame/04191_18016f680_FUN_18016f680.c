
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016f680(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  longlong param_5)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined1 auStack_e8 [32];
  undefined8 local_c8;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98;
  undefined7 uStack_97;
  undefined8 local_88;
  ulonglong local_80;
  undefined8 local_78;
  longlong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_c8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  lVar1 = FUN_18016ebc0(*(undefined8 *)(param_1 + 8),0);
  uVar2 = FUN_1801a4840(param_4,local_68);
  FUN_1801a4800(lVar1,uVar2);
  if (0xf < local_50) {
    operator_delete(local_68[0]);
  }
  *(longlong *)(param_5 + 0x90) = lVar1;
  if (0 < *(int *)(lVar1 + 0x68)) {
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
    FUN_180006470(&local_b8,param_2,0,0xffffffffffffffff);
    local_80 = 0xf;
    local_88 = 0;
    local_98 = 0;
    FUN_180006470(&local_98,param_3,0,0xffffffffffffffff);
    local_78 = param_4;
    local_70 = lVar1;
    FUN_180192720(param_1 + 0x18,&local_b8);
    if (0xf < local_80) {
      operator_delete((void *)CONCAT71(uStack_97,local_98));
    }
    local_80 = 0xf;
    local_88 = 0;
    local_98 = 0;
    if (0xf < local_a0) {
      operator_delete((void *)CONCAT71(uStack_b7,local_b8));
    }
  }
  return;
}

