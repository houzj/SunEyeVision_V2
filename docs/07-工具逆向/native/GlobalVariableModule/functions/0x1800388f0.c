// rea decompile_all
// name: FUN_1800388f0
// address: 0x1800388f0
// body: available
// range: 0x1800388f0-0x18003908f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_1800388f0(undefined8 param_1,undefined8 *param_2,undefined8 param_3,ios_base *param_4,
             char param_5,char *param_6,__uint64 param_7,__uint64 param_8,__uint64 param_9,
             ulonglong param_10)

{
  undefined8 uVar1;
  char cVar2;
  char cVar3;
  char cVar4;
  uint uVar5;
  lconv *plVar6;
  char *pcVar7;
  ulonglong uVar8;
  __int64 _Var9;
  ulonglong uVar10;
  undefined8 *puVar11;
  char *pcVar12;
  undefined8 local_res18;
  undefined1 auStackY_168 [32];
  __uint64 local_130;
  char local_128 [8];
  __uint64 local_120;
  char *local_118;
  uint local_110;
  size_t local_108;
  longlong local_100;
  int local_f8;
  size_t local_f0;
  longlong *local_e8;
  longlong local_e0;
  ctype<char> *local_d8;
  char *local_d0;
  longlong local_c8;
  longlong *local_c0;
  longlong *local_b8;
  longlong local_b0;
  longlong local_a8;
  locale *local_a0;
  locale *local_98;
  undefined8 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined8 local_60;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_58 [32];
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_38 [32];
  ulonglong local_18;
  
  local_68 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_168;
  if ((param_10 == 0) || ((*param_6 != '+' && (*param_6 != '-')))) {
    local_f8 = 0;
  }
  else {
    local_f8 = 1;
  }
  local_130 = (__uint64)local_f8;
  uVar5 = std::ios_base::flags(param_4);
  if ((uVar5 & 0x3000) == 0x3000) {
    local_d0 = "pP";
    if (((local_130 + 2 <= param_10) && (param_6[local_130] == '0')) &&
       ((param_6[local_130 + 1] == 'x' || (param_6[local_130 + 1] == 'X')))) {
      local_130 = local_130 + 2;
    }
  }
  else {
    local_d0 = "eE";
  }
  local_f0 = strcspn(param_6,local_d0);
  local_128[0] = '.';
  local_128[1] = '\0';
  plVar6 = localeconv();
  local_128[0] = *plVar6->decimal_point;
  local_108 = strcspn(param_6,local_128);
  local_a0 = (locale *)std::ios_base::getloc(param_4);
  local_98 = local_a0;
  local_d8 = (ctype<char> *)FUN_18003f550(local_a0);
  FUN_18001b2d0(&local_b0);
  cVar2 = std::ctype<char>::widen(local_d8,'0');
  std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
  basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_58,param_10,'\0');
  pcVar7 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                     (local_58,0);
  pcVar12 = param_6 + param_10;
  std::ctype<char>::widen(local_d8,param_6,pcVar12,pcVar7);
  local_c0 = (longlong *)std::ios_base::getloc(param_4);
  local_b8 = local_c0;
  local_e8 = FUN_18003fd20(local_c0);
  FUN_18001b2d0(&local_a8);
  FUN_18003b430(local_e8,local_38,pcVar12,pcVar7);
  cVar3 = FUN_18003b410(local_e8);
  if (local_108 == param_10) {
    local_120 = param_7 + local_f0;
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::insert
              (local_58,local_f0,param_7,cVar2);
  }
  else {
    local_120 = param_7 + local_108;
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::insert
              (local_58,local_f0,param_9,cVar2);
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::insert
              (local_58,local_108 + 1,param_8,cVar2);
    cVar4 = FUN_18003b3f0(local_e8);
    pcVar7 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       (local_58,local_108);
    *pcVar7 = cVar4;
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::insert
              (local_58,local_108,param_7,cVar2);
  }
  local_118 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                        (local_38,0);
  while (((*local_118 != '\x7f' && ('\0' < *local_118)) &&
         ((ulonglong)(longlong)*local_118 < local_120 - local_130))) {
    local_120 = local_120 - (longlong)*local_118;
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::insert
              (local_58,local_120,1,cVar3);
    if ('\0' < local_118[1]) {
      local_118 = local_118 + 1;
    }
  }
  uVar8 = FUN_180003ee0((longlong)local_58);
  _Var9 = std::ios_base::width(param_4);
  if ((_Var9 < 1) || (uVar10 = std::ios_base::width(param_4), uVar10 <= uVar8)) {
    local_e0 = 0;
  }
  else {
    _Var9 = std::ios_base::width(param_4);
    local_e0 = _Var9 - uVar8;
  }
  local_100 = local_e0;
  local_110 = std::ios_base::flags(param_4);
  local_110 = local_110 & 0x1c0;
  if ((local_110 == 0x40) || (local_110 == 0x100)) {
    if (local_110 == 0x100) {
      pcVar7 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         (local_58,0);
      puVar11 = FUN_180039820(param_1,&local_60,param_3,pcVar7,local_130);
      puVar11 = FUN_1800398a0(param_1,&local_88,*puVar11,param_5,local_100);
      local_res18 = *puVar11;
      local_100 = 0;
    }
    else {
      pcVar7 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         (local_58,0);
      puVar11 = FUN_180039820(param_1,&local_80,param_3,pcVar7,local_130);
      local_res18 = *puVar11;
    }
  }
  else {
    puVar11 = FUN_1800398a0(param_1,&local_90,param_3,param_5,local_100);
    uVar1 = *puVar11;
    local_100 = 0;
    pcVar7 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       (local_58,0);
    puVar11 = FUN_180039820(param_1,&local_78,uVar1,pcVar7,local_130);
    local_res18 = *puVar11;
  }
  local_c8 = uVar8 - local_130;
  pcVar7 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                     (local_58,local_130);
  puVar11 = FUN_180039820(param_1,&local_70,local_res18,pcVar7,local_c8);
  uVar1 = *puVar11;
  std::ios_base::width(param_4,0);
  FUN_1800398a0(param_1,param_2,uVar1,param_5,local_100);
  ~basic_string<>(local_38);
  ~basic_string<>(local_58);
  return param_2;
}

