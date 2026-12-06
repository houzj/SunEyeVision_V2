
undefined8 FUN_180006e40(undefined8 *param_1,undefined8 param_2)

{
  undefined8 uStackX_8;
  
  FUN_180012f40(&uStackX_8,0);
  (*pcRam0000000180853630)(uStackX_8,param_2,0x100);
  (*pcRam00000001808536d0)(uStackX_8,*param_1,param_1[1],param_1[3]);
  FUN_180012fb4(uStackX_8,0);
  return 0;
}

