
undefined1 * FUN_18000ddc0(longlong param_1)

{
  undefined1 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined1 *)
             FUN_1801a49f0(param_1,&std::
                                    basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                    ::RTTI_Type_Descriptor,0x20);
    if (puVar1 == (undefined1 *)0x0) {
      puVar1 = (undefined1 *)0x0;
    }
    else {
      *(undefined8 *)(puVar1 + 0x18) = 0xf;
      *(undefined8 *)(puVar1 + 0x10) = 0;
      *puVar1 = 0;
    }
    FUN_1801a4990(param_1,puVar1,FUN_1800062c0);
    return puVar1;
  }
  puVar1 = operator_new(0x20);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(puVar1 + 0x18) = 0xf;
    *(undefined8 *)(puVar1 + 0x10) = 0;
    *puVar1 = 0;
    return puVar1;
  }
  return (undefined1 *)0x0;
}

