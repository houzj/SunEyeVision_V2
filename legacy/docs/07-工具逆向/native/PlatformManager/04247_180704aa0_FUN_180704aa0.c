
longlong * FUN_180704aa0(longlong param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  longlong *plVar4;
  longlong lStack_18;
  undefined4 uStack_10;
  
  plVar4 = (longlong *)FUN_180704f90(param_1 + 0x10,param_3);
  if (plVar4 != (longlong *)**(longlong **)(param_1 + 0x10)) {
    if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
      plVar1 = (longlong *)*plVar4;
      if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
        cVar3 = *(char *)(plVar1[2] + 0x19);
        plVar2 = (longlong *)plVar1[2];
        while (plVar4 = plVar1, cVar3 == '\0') {
          cVar3 = *(char *)(plVar2[2] + 0x19);
          plVar1 = plVar2;
          plVar2 = (longlong *)plVar2[2];
        }
      }
      else {
        cVar3 = *(char *)(plVar4[1] + 0x19);
        plVar1 = (longlong *)plVar4[1];
        while ((plVar2 = plVar1, cVar3 == '\0' && (plVar4 == (longlong *)*plVar2))) {
          cVar3 = *(char *)(plVar2[1] + 0x19);
          plVar1 = (longlong *)plVar2[1];
          plVar4 = plVar2;
        }
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          plVar4 = plVar2;
        }
      }
    }
    else {
      plVar4 = (longlong *)plVar4[2];
    }
  }
  if ((plVar4 == *(longlong **)(param_1 + 0x10)) ||
     (cVar3 = FUN_180704ba0(param_1,plVar4 + 4,param_3), cVar3 == '\0')) {
    lStack_18 = 0;
    uStack_10 = 0;
  }
  else {
    lStack_18 = plVar4[8];
    uStack_10 = (undefined4)plVar4[9];
  }
  *param_2 = lStack_18;
  *(undefined4 *)(param_2 + 1) = uStack_10;
  return param_2;
}

