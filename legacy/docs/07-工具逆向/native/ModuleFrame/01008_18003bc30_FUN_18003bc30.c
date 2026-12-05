
void FUN_18003bc30(int param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  int *piVar2;
  int *piVar3;
  int *piVar4;
  int local_res8 [2];
  int *local_res10;
  undefined *local_res18;
  
  local_res18 = &DAT_1802b2178;
  local_res8[0] = param_1;
  FUN_1801e5810(&DAT_1802b2178);
  cVar1 = *(char *)((longlong)*(int **)(DAT_1802b21a0 + 2) + 0x19);
  piVar2 = *(int **)(DAT_1802b21a0 + 2);
  piVar4 = DAT_1802b21a0;
  while (piVar3 = piVar2, cVar1 == '\0') {
    if (piVar3[8] < local_res8[0]) {
      piVar2 = *(int **)(piVar3 + 4);
      piVar3 = piVar4;
    }
    else {
      piVar2 = *(int **)piVar3;
    }
    cVar1 = *(char *)((longlong)piVar2 + 0x19);
    piVar4 = piVar3;
  }
  if ((piVar4 == DAT_1802b21a0) || (local_res8[0] < piVar4[8])) {
    local_res10 = local_res8;
    FUN_18003c870();
    FUN_18003c8b0();
    piVar4 = local_res10;
  }
  *(undefined8 *)(piVar4 + 10) = param_2;
  *(undefined8 *)(piVar4 + 0xc) = param_3;
  FUN_1801e5770(&DAT_1802b2178);
  return;
}

