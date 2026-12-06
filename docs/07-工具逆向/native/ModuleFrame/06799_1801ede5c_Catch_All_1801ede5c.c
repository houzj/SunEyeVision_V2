
undefined * Catch_All_1801ede5c(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_180006450(*(undefined8 *)(param_2 + 0x60));
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,4,
                  "[%s@%d] %s Allocate memory failed when try to read key-value data, length=%d",
                  "CControlDelegate::ReadFromSPFormat",0x103b,uVar2,*(undefined4 *)(param_2 + 0x58))
    ;
  }
  return &DAT_180056523;
}

