
void FUN_18071c5c0(longlong *param_1)

{
  char cVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  if (param_1 != (longlong *)0x0) {
    plVar5 = *(longlong **)*param_1;
    if (plVar5 != (longlong *)*param_1) {
      do {
        puVar2 = (undefined8 *)plVar5[5];
        if (puVar2 != (undefined8 *)0x0) {
          (**(code **)*puVar2)(puVar2,1);
        }
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          plVar3 = (longlong *)plVar5[2];
          if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar5 = plVar3;
            plVar3 = (longlong *)*plVar3;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar3 + 0x19);
              plVar5 = plVar3;
              plVar3 = (longlong *)*plVar3;
            }
          }
          else {
            cVar1 = *(char *)(plVar5[1] + 0x19);
            plVar4 = (longlong *)plVar5[1];
            plVar3 = plVar5;
            while ((plVar5 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar5[2]))) {
              cVar1 = *(char *)(plVar5[1] + 0x19);
              plVar4 = (longlong *)plVar5[1];
              plVar3 = plVar5;
            }
          }
        }
      } while (plVar5 != (longlong *)*param_1);
    }
    cVar1 = *(char *)((longlong)*(longlong **)(*param_1 + 8) + 0x19);
    plVar5 = *(longlong **)(*param_1 + 8);
    while (cVar1 == '\0') {
      FUN_1807275d0(param_1,plVar5[2]);
      plVar3 = (longlong *)*plVar5;
      func_0x000180745cac(plVar5);
      plVar5 = plVar3;
      cVar1 = *(char *)((longlong)plVar3 + 0x19);
    }
    *(longlong *)(*param_1 + 8) = *param_1;
    *(longlong *)*param_1 = *param_1;
    *(longlong *)(*param_1 + 0x10) = *param_1;
    param_1[1] = 0;
  }
  return;
}

