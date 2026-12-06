
void FUN_1806acaa0(longlong param_1,undefined8 param_2,uint param_3)

{
  longlong *plVar1;
  longlong lVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  uVar4 = (ulonglong)param_3;
  uVar3 = uVar4;
  if (0 < (int)param_3) {
    do {
      fprintf(param_2,&UNK_1807d194c);
      uVar3 = uVar3 - 1;
    } while (uVar3 != 0);
  }
  fprintf(param_2,&UNK_1807ec9d0,*(longlong *)(param_1 + 0x38) + 0x10);
  plVar1 = *(longlong **)(param_1 + 0x88);
  if (plVar1 != (longlong *)(param_1 + 0x50)) {
    do {
      if (plVar1 == (longlong *)0x0) break;
      fprintf(param_2,&UNK_1807eca04);
      (**(code **)(*plVar1 + 8))(plVar1,param_2,uVar4);
      plVar1 = (longlong *)plVar1[7];
    } while ((*(longlong *)plVar1[5] != 0) || (*(longlong *)plVar1[4] != 0));
  }
  plVar1 = *(longlong **)(param_1 + 0x28);
  if (plVar1 == (longlong *)0x0) {
    fprintf(param_2,&UNK_1807eca08);
  }
  else {
    if ((plVar1 == *(longlong **)(param_1 + 0x30)) &&
       (lVar2 = (**(code **)(*plVar1 + 0x58))(), lVar2 != 0)) {
      fprintf(param_2,&UNK_1807ec9f8);
      (**(code **)(**(longlong **)(param_1 + 0x28) + 8))
                (*(longlong **)(param_1 + 0x28),param_2,param_3 + 1);
    }
    else {
      fprintf(param_2,&UNK_1807ec9f8);
      for (plVar1 = *(longlong **)(param_1 + 0x28); plVar1 != (longlong *)0x0;
          plVar1 = (longlong *)plVar1[9]) {
        lVar2 = (**(code **)(*plVar1 + 0x58))(plVar1);
        if (lVar2 == 0) {
          fprintf(param_2,&UNK_1807d1954);
        }
        (**(code **)(*plVar1 + 8))(plVar1,param_2,param_3 + 1);
      }
      fprintf(param_2,&UNK_1807d1954);
      if (0 < (int)param_3) {
        do {
          fprintf(param_2,&UNK_1807d194c);
          uVar4 = uVar4 - 1;
        } while (uVar4 != 0);
      }
    }
    fprintf(param_2,&UNK_1807ec9fc,*(longlong *)(param_1 + 0x38) + 0x10);
  }
  return;
}

