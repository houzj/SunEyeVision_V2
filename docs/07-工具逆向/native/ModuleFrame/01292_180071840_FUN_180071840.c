
void FUN_180071840(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined1 local_18 [16];
  
  while (param_2 != param_3) {
    lVar4 = FUN_180073700(param_1,(longlong)param_2 + 0x1c);
    FUN_180073730(param_1,local_18,0,lVar4 + 0x1c,lVar4);
    if (*(char *)((longlong)param_2 + 0x19) == '\0') {
      plVar2 = (longlong *)param_2[2];
      if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar2 + 0x19);
        param_2 = plVar2;
        plVar2 = (longlong *)*plVar2;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          param_2 = plVar2;
          plVar2 = (longlong *)*plVar2;
        }
      }
      else {
        cVar1 = *(char *)(param_2[1] + 0x19);
        plVar3 = (longlong *)param_2[1];
        plVar2 = param_2;
        while ((param_2 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)param_2[2]))) {
          cVar1 = *(char *)(param_2[1] + 0x19);
          plVar3 = (longlong *)param_2[1];
          plVar2 = param_2;
        }
      }
    }
  }
  return;
}

