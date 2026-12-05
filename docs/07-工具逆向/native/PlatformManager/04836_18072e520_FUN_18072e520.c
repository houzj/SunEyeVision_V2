
undefined8 * FUN_18072e520(undefined8 param_1)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  
  cVar1 = func_0x00018072e5a0(0);
  puVar2 = (undefined8 *)FUN_1806f62a0(param_1,0x18085a7c0,0x18);
  puVar3 = (undefined8 *)0x0;
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = param_1;
    puVar2[1] = 0;
    puVar2[2] = 0;
    puVar3 = puVar2;
  }
  if (cVar1 == '\0') {
    FUN_1806f6240(param_1,puVar3,&UNK_18072ea40);
  }
  return puVar3;
}

