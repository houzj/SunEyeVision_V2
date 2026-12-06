
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801772e0(longlong param_1,longlong param_2,int param_3)

{
  longlong *plVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined1 auStack_78 [32];
  undefined1 *local_58;
  undefined8 local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  ulonglong uVar4;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  uVar3 = (ulonglong)param_3;
  local_28 = 0xf;
  local_30 = 0;
  local_40 = 0;
  FUN_180006300(&local_40,"File recursively imports itself: ",0x21);
  plVar1 = *(longlong **)(param_1 + 8);
  uVar4 = uVar3;
  if (uVar3 < (ulonglong)(plVar1[1] - *plVar1 >> 5)) {
    do {
      FUN_18001f7a0(&local_40,uVar3 * 0x20 + *plVar1,0,0xffffffffffffffff);
      FUN_18001f5e0(&local_40,&DAT_18020cf54);
      uVar2 = (int)uVar4 + 1;
      uVar4 = (ulonglong)uVar2;
      plVar1 = *(longlong **)(param_1 + 8);
      uVar3 = (ulonglong)(int)uVar2;
    } while (uVar3 < (ulonglong)(plVar1[1] - *plVar1 >> 5));
  }
  FUN_18001f7a0(&local_40,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  local_58 = &local_40;
  FUN_180176450(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
  if (0xf < local_28) {
    operator_delete((void *)CONCAT71(uStack_3f,local_40));
  }
  return;
}

