
longlong * FUN_180079170(longlong *param_1,longlong *param_2)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  lVar2 = *param_1;
  cVar1 = *(char *)(lVar2 + 0x19);
  *param_2 = lVar2;
  if (cVar1 == '\0') {
    plVar3 = *(longlong **)(lVar2 + 0x10);
    if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
      cVar1 = *(char *)(*plVar3 + 0x19);
      plVar4 = (longlong *)*plVar3;
      while (plVar5 = plVar4, cVar1 == '\0') {
        plVar4 = (longlong *)*plVar5;
        cVar1 = *(char *)((longlong)plVar4 + 0x19);
        plVar3 = plVar5;
      }
      *param_1 = (longlong)plVar3;
      return param_2;
    }
    lVar2 = *(longlong *)(lVar2 + 8);
    cVar1 = *(char *)(lVar2 + 0x19);
    while ((cVar1 == '\0' && (*param_1 == *(longlong *)(lVar2 + 0x10)))) {
      *param_1 = lVar2;
      lVar2 = *(longlong *)(lVar2 + 8);
      cVar1 = *(char *)(lVar2 + 0x19);
    }
    *param_1 = lVar2;
  }
  return param_2;
}

