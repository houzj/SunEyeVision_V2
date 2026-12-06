// rea decompile_all
// name: FUN_18003aae0
// address: 0x18003aae0
// body: available
// range: 0x18003aae0-0x18003ab2f inclusive
// range: 0x18003ab35-0x18003ad7f inclusive
// range: 0x18003ad8e-0x18003ada5 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18003aae0(longlong *param_1)

{
  bool bVar1;
  int iVar2;
  longlong *plVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  char *pcVar8;
  void *_Str;
  size_t sVar9;
  size_t _Count;
  undefined1 auStackY_c8 [32];
  int local_88;
  int local_84;
  longlong local_80;
  longlong local_78;
  char *local_70;
  undefined4 local_68;
  char *local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined8 local_38;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_30 [32];
  ulonglong local_10;
  
  local_58 = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStackY_c8;
  plVar3 = param_1;
  if ((param_1[0xf] == 0) || (plVar3 = (longlong *)0x0, *(char *)((longlong)param_1 + 0x81) == '\0')
     ) {
    uVar5 = CONCAT71((int7)((ulonglong)plVar3 >> 8),1);
  }
  else {
    local_68 = 8;
    uVar4 = FUN_180001a20();
    local_80 = *param_1;
    local_84 = (**(code **)(local_80 + 0x18))(param_1,uVar4 & 0xffffffff);
    uVar5 = FUN_180001a20();
    local_88 = (int)uVar5;
    bVar1 = eq_int_type(&local_88,&local_84);
    if (bVar1) {
      uVar5 = 0;
    }
    else {
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
      basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_30,8,'\0');
      while( true ) {
        puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_48);
        local_78 = FUN_180009510(puVar6);
        lVar7 = FUN_180003ee0((longlong)local_30);
        local_70 = (char *)(local_78 + lVar7);
        puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_38);
        pcVar8 = (char *)FUN_180009510(puVar6);
        iVar2 = std::codecvt<char,char,int>::unshift
                          ((codecvt<char,char,int> *)param_1[0xf],(int *)((longlong)param_1 + 0x84),
                           pcVar8,local_70,&local_60);
        if (iVar2 == 0) {
          *(undefined1 *)((longlong)param_1 + 0x81) = 0;
        }
        else if (iVar2 != 1) {
          if (iVar2 != 3) {
            ~basic_string<>(local_30);
            return 0;
          }
          ~basic_string<>(local_30);
          return 1;
        }
        puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_50);
        lVar7 = FUN_180009510(puVar6);
        _Count = (longlong)local_60 - lVar7;
        if (_Count != 0) {
          puVar6 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)local_30,&local_40);
          _Str = (void *)FUN_180009510(puVar6);
          sVar9 = fwrite(_Str,1,_Count,(FILE *)param_1[0x12]);
          if (_Count != sVar9) {
            ~basic_string<>(local_30);
            return 0;
          }
        }
        if (*(char *)((longlong)param_1 + 0x81) == '\0') break;
        if (_Count == 0) {
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
                    (local_30,8,'\0');
        }
      }
      ~basic_string<>(local_30);
      uVar5 = 1;
    }
  }
  return uVar5;
}

