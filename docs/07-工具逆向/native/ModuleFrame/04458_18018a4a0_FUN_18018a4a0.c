
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18018a4a0(longlong param_1,undefined8 param_2)

{
  char cVar1;
  ulonglong uVar2;
  longlong lVar4;
  undefined1 auStack_138 [32];
  longlong *local_118;
  longlong *local_110;
  undefined8 local_108;
  undefined1 local_f8 [24];
  undefined8 local_e0;
  ulonglong local_18;
  longlong *plVar3;
  
  local_108 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  plVar3 = (longlong *)local_18;
  if (*(longlong *)(param_1 + 8) == 0) {
LAB_18018a4d9:
    uVar2 = (ulonglong)plVar3 & 0xffffffffffffff00;
  }
  else {
    FUN_1801905a0(*(longlong *)(param_1 + 0x20) + 0x58,&local_118,param_2);
    lVar4 = 0;
    if (local_118 != local_110) {
      do {
        lVar4 = lVar4 + 1;
        local_118 = (longlong *)*local_118;
      } while (local_118 != local_110);
      plVar3 = local_118;
      if (lVar4 != 0) goto LAB_18018a4d9;
    }
    FUN_1801b5240(local_f8);
    cVar1 = FUN_180186730(param_1,param_2);
    if ((((cVar1 == '\0') &&
         (cVar1 = (**(code **)(**(longlong **)(param_1 + 8) + 0x10))
                            (*(longlong **)(param_1 + 8),param_2,local_f8), cVar1 != '\0')) &&
        (lVar4 = FUN_180183920(*(undefined8 *)(param_1 + 0x20),local_e0), lVar4 == 0)) &&
       (lVar4 = FUN_180179a00(param_1,local_f8), lVar4 != 0)) {
      uVar2 = 1;
    }
    else {
      FUN_180172190(*(longlong *)(param_1 + 0x20) + 0x58,&local_118,param_2,DAT_1802b1584);
      uVar2 = 0;
    }
    FUN_1801b5680(local_f8);
  }
  return uVar2;
}

