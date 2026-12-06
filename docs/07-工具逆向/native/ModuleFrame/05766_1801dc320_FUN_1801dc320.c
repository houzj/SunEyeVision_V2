
undefined8 * FUN_1801dc320(undefined8 param_1)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  
  cVar1 = FUN_1801dc3a0(0);
  puVar2 = (undefined8 *)
           FUN_1801a49f0(param_1,&google::protobuf::
                                  RepeatedPtrField<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>_>
                                  ::RTTI_Type_Descriptor,0x18);
  puVar3 = (undefined8 *)0x0;
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = param_1;
    puVar2[1] = 0;
    puVar2[2] = 0;
    puVar3 = puVar2;
  }
  if (cVar1 == '\0') {
    FUN_1801a4990(param_1,puVar3,&LAB_1801dc840);
  }
  return puVar3;
}

