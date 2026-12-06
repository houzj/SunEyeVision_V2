
void FUN_1806a9520(longlong param_1,undefined8 param_2,int *param_3)

{
  char cVar1;
  int *piVar2;
  longlong lVar3;
  int *piVar4;
  int *piVar5;
  int *piVar6;
  int *piStackX_8;
  int aiStack_28 [2];
  undefined8 uStack_20;
  
  uStack_20 = 0xfffffffffffffffe;
  aiStack_28[0] = 0x430;
  FUN_1806a9690(param_1,0x430);
  if (param_1 != 0) {
    EnterCriticalSection(param_1);
  }
  piVar2 = *(int **)(param_1 + 0x28);
  cVar1 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
  piStackX_8 = piVar2;
  piVar6 = *(int **)(piVar2 + 2);
  while (cVar1 == '\0') {
    if (piVar6[8] < aiStack_28[0]) {
      piVar4 = *(int **)(piVar6 + 4);
      piVar6 = piStackX_8;
    }
    else {
      piVar4 = *(int **)piVar6;
    }
    piStackX_8 = piVar6;
    piVar6 = piVar4;
    cVar1 = *(char *)((longlong)piVar4 + 0x19);
  }
  if ((piStackX_8 == piVar2) || (aiStack_28[0] < piStackX_8[8])) {
    piStackX_8 = piVar2;
  }
  if (piStackX_8 == *(int **)(param_1 + 0x28)) {
    piVar2 = *(int **)(param_1 + 0x28);
    cVar1 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
    piVar6 = piVar2;
    piVar4 = *(int **)(piVar2 + 2);
    while (cVar1 == '\0') {
      if (piVar4[8] < aiStack_28[0]) {
        piVar5 = *(int **)(piVar4 + 4);
        piVar4 = piVar6;
      }
      else {
        piVar5 = *(int **)piVar4;
      }
      piVar6 = piVar4;
      piVar4 = piVar5;
      cVar1 = *(char *)((longlong)piVar5 + 0x19);
    }
    if ((piVar6 == piVar2) || (aiStack_28[0] < piVar6[8])) {
      piStackX_8 = aiStack_28;
      lVar3 = FUN_1806a9cc0(param_1 + 0x28,aiStack_28[0],&piStackX_8);
      FUN_1806a9d50(param_1 + 0x28,&piStackX_8,piVar6,lVar3 + 0x20,lVar3);
      piVar6 = piStackX_8;
    }
    if (param_3 == piVar6 + 10) goto code_r0x0001806a9670;
    *(undefined8 *)(piVar6 + 10) = *(undefined8 *)param_3;
    *(undefined8 *)(piVar6 + 0xc) = *(undefined8 *)(param_3 + 2);
  }
  else {
    if (param_3 == piStackX_8 + 10) goto code_r0x0001806a9670;
    *(undefined8 *)(piStackX_8 + 10) = *(undefined8 *)param_3;
    *(undefined8 *)(piStackX_8 + 0xc) = *(undefined8 *)(param_3 + 2);
    piVar6 = piStackX_8;
  }
  if (piVar6 + 0xe != param_3 + 4) {
    FUN_180577f30(piVar6 + 0xe,param_3 + 4,0,0xffffffffffffffff);
  }
code_r0x0001806a9670:
  LeaveCriticalSection(param_1);
  return;
}

