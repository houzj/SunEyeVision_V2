
void FUN_1805a1ad0(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1805a1ad0(param_1,param_2[2]);
    plVar2 = (longlong *)param_2[5];
    plVar3 = (longlong *)*param_2;
    plVar4 = (longlong *)*plVar2;
    *plVar2 = (longlong)plVar2;
    *(longlong *)(param_2[5] + 8) = param_2[5];
    param_2[6] = 0;
    if (plVar4 != (longlong *)param_2[5]) {
      do {
        plVar4 = (longlong *)*plVar4;
        __3_YAXPEAX_Z();
      } while (plVar4 != (longlong *)param_2[5]);
    }
    __3_YAXPEAX_Z(param_2[5]);
    __3_YAXPEAX_Z(param_2);
    param_2 = plVar3;
    cVar1 = *(char *)((longlong)plVar3 + 0x19);
  }
  return;
}

