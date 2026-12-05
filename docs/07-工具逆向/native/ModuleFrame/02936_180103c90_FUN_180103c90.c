
undefined8 * FUN_180103c90(longlong param_1,char *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  int iVar3;
  char *_Str1;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  
  puVar6 = (undefined8 *)0x0;
  puVar4 = *(undefined8 **)(param_1 + 0x70);
  puVar2 = puVar6;
  do {
    puVar1 = puVar4;
    if (puVar1 == (undefined8 *)0x0) {
LAB_180103cf7:
      puVar4 = (undefined8 *)
               (**(code **)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x188) + 0x10))();
      if (puVar4 != (undefined8 *)0x0) {
        *puVar4 = tinyxml2::XMLAttribute::vftable;
        *(undefined4 *)(puVar4 + 1) = 0;
        puVar4[2] = 0;
        puVar4[3] = 0;
        *(undefined4 *)(puVar4 + 4) = 0;
        puVar4[5] = 0;
        puVar4[6] = 0;
        *(undefined4 *)(puVar4 + 7) = 0;
        puVar4[8] = 0;
        puVar4[9] = 0;
        puVar6 = puVar4;
      }
      plVar5 = (longlong *)(*(longlong *)(param_1 + 8) + 0x188);
      puVar6[9] = plVar5;
      (**(code **)(*plVar5 + 0x20))();
      if (puVar2 == (undefined8 *)0x0) {
        *(undefined8 **)(param_1 + 0x70) = puVar6;
      }
      else {
        puVar2[8] = puVar6;
      }
      FUN_180101fb0(puVar6 + 1,param_2);
      return puVar6;
    }
    _Str1 = (char *)FUN_1801022b0(puVar1 + 1);
    if ((_Str1 == param_2) || (iVar3 = strncmp(_Str1,param_2,0x7fffffff), iVar3 == 0)) {
      if (puVar1 != (undefined8 *)0x0) {
        return puVar1;
      }
      goto LAB_180103cf7;
    }
    puVar4 = (undefined8 *)puVar1[8];
    puVar2 = puVar1;
  } while( true );
}

