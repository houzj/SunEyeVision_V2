
longlong * FUN_1800b1430(undefined8 param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *local_res18;
  
  local_res18 = param_3;
  if ((param_3 == (longlong *)*DAT_1802b3f30) && (param_4 == DAT_1802b3f30)) {
    FUN_1800b13b0(&DAT_1802b3f30,DAT_1802b3f30[1]);
    DAT_1802b3f30[1] = (longlong)DAT_1802b3f30;
    *DAT_1802b3f30 = (longlong)DAT_1802b3f30;
    DAT_1802b3f30[2] = (longlong)DAT_1802b3f30;
    DAT_1802b3f38 = 0;
    *param_2 = *DAT_1802b3f30;
    return param_2;
  }
  while (local_res18 != param_4) {
    if (*(char *)((longlong)local_res18 + 0x19) == '\0') {
      plVar2 = (longlong *)local_res18[2];
      if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar2 + 0x19);
        local_res18 = plVar2;
        plVar2 = (longlong *)*plVar2;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          local_res18 = plVar2;
          plVar2 = (longlong *)*plVar2;
        }
      }
      else {
        cVar1 = *(char *)(local_res18[1] + 0x19);
        plVar3 = (longlong *)local_res18[1];
        plVar2 = local_res18;
        while ((local_res18 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)local_res18[2]))) {
          cVar1 = *(char *)(local_res18[1] + 0x19);
          plVar3 = (longlong *)local_res18[1];
          plVar2 = local_res18;
        }
      }
    }
    FUN_1800b1540();
  }
  *param_2 = (longlong)local_res18;
  return param_2;
}

