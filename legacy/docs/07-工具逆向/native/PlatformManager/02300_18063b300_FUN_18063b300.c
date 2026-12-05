
undefined8
FUN_18063b300(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined8 uStack_18;
  undefined4 uStack_10;
  undefined1 uStack_c;
  
  uStack_40 = 0;
  uStack_38 = 0;
  uStack_30 = 0;
  uStack_28 = 0;
  uStack_20 = 0;
  uStack_18 = 0x200;
  uStack_10 = 0x144;
  uStack_c = 0;
  uStack_48 = param_2;
  cVar1 = FUN_18063b3c0(0,&uStack_48,param_3,param_4,0xfffffffffffffffe);
  if (cVar1 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_38);
    uVar2 = 0xe0000109;
  }
  else {
    free(uStack_30);
    __3_YAXPEAX_Z(uStack_38);
    uVar2 = 0;
  }
  return uVar2;
}

