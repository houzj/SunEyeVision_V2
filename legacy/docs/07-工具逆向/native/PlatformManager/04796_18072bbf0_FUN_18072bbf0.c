
longlong * FUN_18072bbf0(longlong param_1)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  if (param_1 != 0) {
    cVar1 = func_0x00018072e5a0(0,0);
    plVar3 = (longlong *)FUN_1806f62a0(param_1,0x18085a450,0x18);
    plVar2 = (longlong *)0x0;
    if (plVar3 != (longlong *)0x0) {
      *plVar3 = param_1;
      plVar3[1] = 0;
      plVar3[2] = 0;
      plVar2 = plVar3;
    }
    if (cVar1 == '\0') {
      FUN_1806f6240(param_1,plVar2,&UNK_180707000);
    }
    return plVar2;
  }
  plVar2 = (longlong *)func_0x000180745d1e();
  if (plVar2 == (longlong *)0x0) {
    return (longlong *)0x0;
  }
  *plVar2 = 0;
  plVar2[1] = 0;
  plVar2[2] = 0;
  return plVar2;
}

