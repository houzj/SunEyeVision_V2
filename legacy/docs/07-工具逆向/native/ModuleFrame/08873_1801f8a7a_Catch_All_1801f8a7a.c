
undefined8 Catch_All_1801f8a7a(void)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Allocate memory failed",
                  "CProcedureThreadPoolImpl::OnAddProcedure",0x4c);
  }
  return 0x1800fd44b;
}

