
void FUN_1805bf080(undefined8 *param_1,longlong *param_2,longlong *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  undefined1 auStackX_20 [8];
  
  while (param_2 != param_3) {
    uVar2 = *param_1;
    lVar5 = FUN_1805bf570(param_1,param_2 + 4);
    FUN_1805a3150(param_1,auStackX_20,uVar2,lVar5 + 0x20,lVar5);
    if (*(char *)((longlong)param_2 + 0x19) == '\0') {
      plVar3 = (longlong *)param_2[2];
      if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar3 + 0x19);
        param_2 = plVar3;
        plVar3 = (longlong *)*plVar3;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          param_2 = plVar3;
          plVar3 = (longlong *)*plVar3;
        }
      }
      else {
        cVar1 = *(char *)(param_2[1] + 0x19);
        plVar4 = (longlong *)param_2[1];
        plVar3 = param_2;
        while ((param_2 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)param_2[2]))) {
          cVar1 = *(char *)(param_2[1] + 0x19);
          plVar4 = (longlong *)param_2[1];
          plVar3 = param_2;
        }
      }
    }
  }
  return;
}

