
undefined * Catch_All_1801ef9ff(undefined8 param_1,longlong param_2)

{
  undefined4 uVar1;
  char cVar2;
  undefined8 uVar3;
  
  cVar2 = FUN_18001dbc0(4);
  if (cVar2 != '\0') {
    uVar1 = *(undefined4 *)(**(longlong **)(param_2 + 0x130) + 0x2c);
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,4,"[%s@%d] Allocate memory failed for global varialbe module[%d]",
                  "CControlDelegate::GetCurrentConfigOfSolution",0x1cc4,uVar1);
  }
  return &DAT_180068acf;
}

