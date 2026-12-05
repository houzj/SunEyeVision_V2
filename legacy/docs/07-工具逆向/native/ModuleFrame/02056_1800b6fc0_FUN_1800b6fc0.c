
void FUN_1800b6fc0(longlong param_1)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *local_30;
  undefined8 local_28;
  undefined1 local_20 [24];
  
  local_30 = (longlong *)0x0;
  local_28 = 0;
  local_30 = (longlong *)FUN_180079120(&local_30);
  plVar4 = (longlong *)**(longlong **)(param_1 + 0x18);
  if (plVar4 != *(longlong **)(param_1 + 0x18)) {
    do {
      FUN_180071bb0(&local_30,local_20,0,plVar4 + 4,DAT_1802b2205);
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
    } while (plVar4 != *(longlong **)(param_1 + 0x18));
  }
  plVar4 = (longlong *)*local_30;
  if (plVar4 != local_30) {
    do {
      FUN_1800b6840(param_1,*(undefined4 *)((longlong)plVar4 + 0x1c));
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
    } while (plVar4 != local_30);
  }
  cVar1 = *(char *)(local_30[1] + 0x19);
  plVar4 = (longlong *)local_30[1];
  while (cVar1 == '\0') {
    FUN_18003c700(&local_30,plVar4[2]);
    plVar2 = (longlong *)*plVar4;
    operator_delete(plVar4);
    plVar4 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  local_30[1] = (longlong)local_30;
  *local_30 = (longlong)local_30;
  local_30[2] = (longlong)local_30;
  local_28 = 0;
  operator_delete(local_30);
  return;
}

