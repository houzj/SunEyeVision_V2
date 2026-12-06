
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1802034f0(void)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  void *pvVar4;
  undefined1 local_res8 [8];
  undefined1 local_res10 [8];
  
  cVar1 = *(char *)((longlong)*(longlong **)((longlong)DAT_1802b4560 + 8) + 0x19);
  plVar3 = *(longlong **)((longlong)DAT_1802b4560 + 8);
  while (cVar1 == '\0') {
    FUN_18003c700(&DAT_1802b4560,plVar3[2]);
    plVar2 = (longlong *)*plVar3;
    FUN_180006880(local_res8);
    FUN_1800016e0(local_res8,(longlong)plVar3 + 0x1c);
    FUN_180006880(local_res10);
    operator_delete(plVar3);
    plVar3 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  *(void **)((longlong)DAT_1802b4560 + 8) = DAT_1802b4560;
  *(void **)DAT_1802b4560 = DAT_1802b4560;
  *(void **)((longlong)DAT_1802b4560 + 0x10) = DAT_1802b4560;
  pvVar4 = DAT_1802b4560;
  _DAT_1802b4568 = 0;
  FUN_180006880(local_res8);
  FUN_1800016e0(local_res8,pvVar4);
  FUN_180006880(local_res8);
  FUN_1800016e0(local_res8,(longlong)pvVar4 + 8);
  FUN_180006880(local_res8);
  FUN_1800016e0(local_res8,(longlong)pvVar4 + 0x10);
  FUN_180006880(local_res8);
  operator_delete(pvVar4);
  return;
}

