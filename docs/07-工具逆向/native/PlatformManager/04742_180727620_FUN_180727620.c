
void FUN_180727620(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_180727620(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    if (param_2[5] != 0) {
      func_0x000180745cac();
      param_2[5] = 0;
      param_2[6] = 0;
      param_2[7] = 0;
    }
    func_0x000180745cac(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

