
undefined8 * FUN_180106580(longlong param_1,longlong *param_2)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)(**(code **)(*param_2 + 0x10))(param_2);
  if (puVar1 != (undefined8 *)0x0) {
    puVar1[1] = param_1;
    puVar1[2] = 0;
    *(undefined4 *)(puVar1 + 3) = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    *(undefined4 *)(puVar1 + 6) = 0;
    puVar1[7] = 0;
    puVar1[8] = 0;
    puVar1[9] = 0;
    puVar1[10] = 0;
    puVar1[0xb] = 0;
    puVar1[0xc] = 0;
    *puVar1 = tinyxml2::XMLElement::vftable;
    *(undefined4 *)(puVar1 + 0xd) = 0;
    puVar1[0xe] = 0;
  }
  puVar1[0xc] = param_2;
  FUN_180106160(param_1 + 0xa8,puVar1);
  return puVar1;
}

