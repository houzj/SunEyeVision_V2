
undefined8 FUN_1801485bc(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  
  puVar1 = (undefined8 *)func_0x000180746094(0x10);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = param_2;
    puVar1[1] = param_3;
    lVar2 = func_0x0001807460a0(0,0,FUN_180148590,puVar1,0,0);
    *param_1 = lVar2;
    if (lVar2 != 0) {
      return 0;
    }
    func_0x00018074608e(puVar1);
  }
  return 0xffffffff;
}

