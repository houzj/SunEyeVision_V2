
void FUN_1801e2aa0(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 uVar6;
  longlong *local_20;
  undefined8 local_18;
  undefined8 local_10;
  
  uVar6 = 0xfffffffffffffffe;
  if (param_1[2] == param_2[2]) {
    if (param_1 != param_2) {
      lVar2 = *param_1;
      *param_1 = *param_2;
      *param_2 = lVar2;
      lVar2 = param_1[1];
      param_1[1] = param_2[1];
      param_2[1] = lVar2;
    }
  }
  else {
    local_20 = (longlong *)0x0;
    local_18 = 0;
    local_20 = (longlong *)FUN_1801e3150(&local_20);
    local_10 = 0;
    plVar5 = *(longlong **)*param_2;
    if (plVar5 != (longlong *)*param_2) {
      do {
        FUN_1801df050(&local_20,(int)plVar5[4],plVar5 + 5,param_4,uVar6);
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
      } while (plVar5 != (longlong *)*param_2);
    }
    FUN_1801dddf0(param_2);
    plVar5 = *(longlong **)*param_1;
    if (plVar5 != (longlong *)*param_1) {
      do {
        FUN_1801df050(param_2,(int)plVar5[4],plVar5 + 5,param_4,uVar6);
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
    FUN_1801dddf0(param_1);
    plVar5 = (longlong *)*local_20;
    if (plVar5 != local_20) {
      do {
        FUN_1801df050(param_1,(int)plVar5[4],plVar5 + 5);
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
      } while (plVar5 != local_20);
    }
    FUN_1801dc8a0(&local_20);
  }
  return;
}

