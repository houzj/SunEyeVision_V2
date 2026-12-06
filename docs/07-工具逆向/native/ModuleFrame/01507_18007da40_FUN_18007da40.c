
void FUN_18007da40(undefined8 param_1,undefined4 param_2)

{
  undefined8 uVar1;
  char cVar2;
  
  cVar2 = FUN_18001dbc0(0);
  if (cVar2 != '\0') {
    uVar1 = FUN_18001db50();
    FUN_180015b40(uVar1,0,"[%s@%d] Clear custom output mapping for procedure %d",
                  "CCustomOutputMapping::OnRemoveProcedure",0x10e,param_2);
  }
  FUN_18007d650(param_1,param_2);
  return;
}

