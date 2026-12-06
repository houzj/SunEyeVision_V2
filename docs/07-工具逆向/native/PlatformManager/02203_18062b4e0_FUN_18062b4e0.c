
undefined4 FUN_18062b4e0(void)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong *in_R9;
  undefined8 in_stack_00000028;
  undefined8 in_stack_00000038;
  
  puVar4 = (undefined8 *)(*in_R9 + 0x20);
  if (0xf < *(ulonglong *)(*in_R9 + 0x38)) {
    puVar4 = (undefined8 *)*puVar4;
  }
  atoi(puVar4);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uVar2 = FUN_1805edea0(0x180879580);
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    in_R9 = (longlong *)*in_R9;
    if (0xf < (ulonglong)in_R9[3]) {
      in_R9 = (longlong *)*in_R9;
    }
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,1,&UNK_1807e1ec0,&UNK_1807e1f00,CONCAT44(in_stack_00000028._4_4_,0x178d),
                  in_R9,CONCAT44(in_stack_00000038._4_4_,uVar2));
  }
  return uVar2;
}

