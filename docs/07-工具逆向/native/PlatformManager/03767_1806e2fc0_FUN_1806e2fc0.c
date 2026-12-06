
longlong FUN_1806e2fc0(undefined8 *param_1,undefined8 param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  undefined1 auStackX_8 [8];
  longlong *plStack_18;
  longlong *plStack_10;
  
  FUN_1806df5c0(param_1,&plStack_18,param_2);
  lVar5 = 0;
  plVar4 = plStack_18;
  while (plVar4 != plStack_10) {
    lVar5 = lVar5 + 1;
    if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
      plVar2 = (longlong *)plVar4[2];
      if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar2 + 0x19);
        plVar4 = plVar2;
        plVar2 = (longlong *)*plVar2;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          plVar4 = plVar2;
          plVar2 = (longlong *)*plVar2;
        }
      }
      else {
        cVar1 = *(char *)(plVar4[1] + 0x19);
        plVar3 = (longlong *)plVar4[1];
        plVar2 = plVar4;
        while ((plVar4 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar4[2]))) {
          cVar1 = *(char *)(plVar4[1] + 0x19);
          plVar3 = (longlong *)plVar4[1];
          plVar2 = plVar4;
        }
      }
    }
  }
  if ((plStack_18 == *(longlong **)*param_1) && (plStack_10 == (longlong *)*param_1)) {
    FUN_180727ad0(param_1);
  }
  else {
    while (plStack_18 != plStack_10) {
      plVar4 = plStack_18;
      if (*(char *)((longlong)plStack_18 + 0x19) == '\0') {
        plVar4 = (longlong *)plStack_18[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar4 + 0x19);
          plVar2 = (longlong *)*plVar4;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar2 + 0x19);
            plVar4 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar1 = *(char *)(plStack_18[1] + 0x19);
          plVar3 = (longlong *)plStack_18[1];
          plVar2 = plStack_18;
          while ((plVar4 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar4[2]))) {
            cVar1 = *(char *)(plVar4[1] + 0x19);
            plVar3 = (longlong *)plVar4[1];
            plVar2 = plVar4;
          }
        }
      }
      FUN_18072d970(param_1,auStackX_8,plStack_18);
      plStack_18 = plVar4;
    }
  }
  return lVar5;
}

