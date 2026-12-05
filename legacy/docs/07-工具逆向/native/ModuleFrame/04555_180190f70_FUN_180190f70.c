
longlong FUN_180190f70(undefined8 *param_1,undefined8 param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  undefined1 local_res8 [8];
  longlong *local_18;
  longlong *local_10;
  
  FUN_18018d340(param_1,&local_18,param_2);
  lVar5 = 0;
  plVar4 = local_18;
  while (plVar4 != local_10) {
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
  if ((local_18 == *(longlong **)*param_1) && (local_10 == (longlong *)*param_1)) {
    FUN_180190140(param_1);
  }
  else {
    while (local_18 != local_10) {
      plVar4 = local_18;
      if (*(char *)((longlong)local_18 + 0x19) == '\0') {
        plVar4 = (longlong *)local_18[2];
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
          cVar1 = *(char *)(local_18[1] + 0x19);
          plVar3 = (longlong *)local_18[1];
          plVar2 = local_18;
          while ((plVar4 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar4[2]))) {
            cVar1 = *(char *)(plVar4[1] + 0x19);
            plVar3 = (longlong *)plVar4[1];
            plVar2 = plVar4;
          }
        }
      }
      FUN_180191590(param_1,local_res8,local_18);
      local_18 = plVar4;
    }
  }
  return lVar5;
}

