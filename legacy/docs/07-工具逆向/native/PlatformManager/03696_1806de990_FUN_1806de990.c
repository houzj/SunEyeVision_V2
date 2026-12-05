
void FUN_1806de990(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  code *pcVar1;
  longlong *plVar2;
  
  plVar2 = (longlong *)func_0x000180745d1e(0x28);
  if (plVar2 == (longlong *)0x0) {
    __Xbad_alloc_std__YAXXZ();
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  if (param_2 == (longlong *)0x0) {
    param_2 = plVar2;
    param_3 = plVar2;
  }
  *plVar2 = (longlong)param_2;
  if (plVar2 + 1 != (longlong *)0x0) {
    plVar2[1] = (longlong)param_3;
  }
  return;
}

