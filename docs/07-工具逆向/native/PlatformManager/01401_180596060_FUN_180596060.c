
void FUN_180596060(longlong *param_1)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cc2d8,&UNK_1807cc318,600);
  }
  plVar3 = *(longlong **)*param_1;
  if (plVar3 != (longlong *)*param_1) {
    do {
      *(undefined4 *)(plVar3 + 4) = 1;
      plVar3 = (longlong *)*plVar3;
    } while (plVar3 != (longlong *)*param_1);
  }
  return;
}

