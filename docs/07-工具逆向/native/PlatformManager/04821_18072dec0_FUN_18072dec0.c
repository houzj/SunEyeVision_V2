
undefined8 *
FUN_18072dec0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  
  if (param_1 != 0) {
    cVar1 = func_0x00018072e5a0(0,0,param_3,param_4,0xfffffffffffffffe);
    puVar2 = (undefined8 *)FUN_1806f62a0(param_1,0x18085a620,0x10);
    if (puVar2 == (undefined8 *)0x0) {
      puVar2 = (undefined8 *)0x0;
    }
    else {
      *puVar2 = 0;
      puVar2[1] = 0;
      if (param_1 != 0) {
        plVar3 = (longlong *)FUN_180579270(param_1,8);
        puVar2[1] = plVar3;
        *plVar3 = param_1;
      }
    }
    if (cVar1 == '\0') {
      FUN_1806f6240(param_1,puVar2,&UNK_18072ea20);
    }
    return puVar2;
  }
  puVar2 = (undefined8 *)func_0x000180745d1e();
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = 0;
    puVar2[1] = 0;
    return puVar2;
  }
  return (undefined8 *)0x0;
}

