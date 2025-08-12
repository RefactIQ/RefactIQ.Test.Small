# Intentional Mistakes (200)
001. `Controllers/HomeController.cs` — SQL injection via string concatenation in Action0
002. `Controllers/HomeController.cs` — sync-over-async .Result call in Action0
003. `Controllers/AccountController.cs` — empty catch block in Action1
004. `Services/UserService.cs` — MD5 used for password hashing
005. `Services/EmailService.cs` — Static mutable global cache
006. `Models/User.cs` — Plaintext Password property
007. `Data/UserRepository.cs` — Connection string hardcoded in repository
008. `Controllers/GodController.cs` — God object controller with multiple responsibilities
009. `Utils/StringHelper.cs` — Duplicate utility class (also in DuplicateUtils)
010. `Views/Orders/Index.cshtml` — Business logic in view (inline @if and variables)
011. `Models/User.cs` — SQL concatenation (injection risk)
012. `Models/Cart.cs` — Empty catch block
013. `Controllers/ProductsController.cs` — Inconsistent naming (camel vs Pascal)
014. `Controllers/ReportsController.cs` — Predictable Random used for tokens
015. `Data/AuditLogRepository.cs` — Empty catch block
016. `Data/ProductRepository.cs` — Use of Thread.Sleep in async method
017. `Controllers/AdminController.cs` — Broad catch (Exception)
018. `Models/AuditLog.cs` — Long switch statement smell
019. `Controllers/ProductsController.cs` — Public mutable field
020. `Controllers/UsersController.cs` — Inconsistent naming (camel vs Pascal)
021. `Models/AuditLog.cs` — Empty catch block
022. `DuplicateUtils/StringHelper.cs` — Commented-out code retained
023. `Controllers/BillingController.cs` — Public mutable field
024. `Views/Home/Index.cshtml` — Commented-out code retained
025. `Controllers/OrdersController.cs` — Commented-out code retained
026. `Data/AuditLogRepository.cs` — Large method with too many responsibilities
027. `Controllers/OrdersController.cs` — Public mutable field
028. `Controllers/AdminController.cs` — Inconsistent naming (camel vs Pascal)
029. `Controllers/MetricsController.cs` — Dead code branch
030. `Models/Preference.cs` — SQL concatenation (injection risk)
031. `Data/AddressRepository.cs` — Hardcoded connection string
032. `Data/PreferenceRepository.cs` — Dead code branch
033. `Data/CartRepository.cs` — Blocking call in async context
034. `Controllers/ReportsController.cs` — Commented-out code retained
035. `Data/PreferenceRepository.cs` — Use of Thread.Sleep in async method
036. `Models/Invoice.cs` — Hardcoded connection string
037. `Data/CartRepository.cs` — Broad catch (Exception)
038. `Data/PreferenceRepository.cs` — Empty catch block
039. `Data/ProjectRepository.cs` — Use of Thread.Sleep in async method
040. `Data/OrderRepository.cs` — Inconsistent naming (camel vs Pascal)
041. `Models/AuditLog.cs` — Null-forgiving operator misused
042. `Models/Project.cs` — Commented-out code retained
043. `Models/Project.cs` — Predictable Random used for tokens
044. `Services/TagService.cs` — Public mutable field
045. `Controllers/GodController.cs` — Blocking call in async context
046. `Views/Products/Index.cshtml` — Public mutable field
047. `Controllers/UsersController.cs` — Commented-out code retained
048. `Services/TagService.cs` — Business logic inside view
049. `Data/OrderRepository.cs` — Null-forgiving operator misused
050. `Views/Reports/Index.cshtml` — Copy-paste duplicate
051. `Services/ImportService.cs` — Missing validation and error handling
052. `Controllers/ProductsController.cs` — Hardcoded connection string
053. `Data/ProductRepository.cs` — Long switch statement smell
054. `Services/UserService.cs` — Null-forgiving operator misused
055. `Controllers/SearchController.cs` — Business logic inside controller
056. `Models/Preference.cs` — Empty catch block
057. `Views/Admin/Index.cshtml` — Broad catch (Exception)
058. `Views/Metrics/Index.cshtml` — Inconsistent naming (camel vs Pascal)
059. `Data/PreferenceRepository.cs` — Null-forgiving operator misused
060. `Models/Order.cs` — Predictable Random used for tokens
061. `Data/TeamRepository.cs` — Business logic inside controller
062. `Data/AuditLogRepository.cs` — Copy-paste duplicate
063. `Controllers/ProductsController.cs` — Broad catch (Exception)
064. `Services/ExportService.cs` — Business logic inside controller
065. `Views/Products/Index.cshtml` — Broad catch (Exception)
066. `Controllers/OrdersController.cs` — Dead code branch
067. `Views/Account/Index.cshtml` — Commented-out code retained
068. `Views/Orders/Index.cshtml` — Copy-paste duplicate
069. `Services/ImportService.cs` — Large method with too many responsibilities
070. `Views/Admin/Index.cshtml` — Predictable Random used for tokens
071. `Controllers/AccountController.cs` — Copy-paste duplicate
072. `Models/Product.cs` — Blocking call in async context
073. `Data/ProjectRepository.cs` — Hardcoded connection string
074. `Data/OrderRepository.cs` — Empty catch block
075. `Services/PaymentService.cs` — Dead code branch
076. `Controllers/MetricsController.cs` — Public mutable field
077. `Models/Cart.cs` — Large method with too many responsibilities
078. `Data/OrderRepository.cs` — Broad catch (Exception)
079. `Services/UserService.cs` — Copy-paste duplicate
080. `Models/Cart.cs` — Inconsistent naming (camel vs Pascal)
081. `Services/ExportService.cs` — SQL concatenation (injection risk)
082. `DuplicateUtils/StringHelper.cs` — Long switch statement smell
083. `Data/CartRepository.cs` — Static mutable global
084. `Views/Users/Index.cshtml` — Long switch statement smell
085. `Models/Product.cs` — Large method with too many responsibilities
086. `Services/ReportingService.cs` — SQL concatenation (injection risk)
087. `Controllers/UsersController.cs` — Blocking call in async context
088. `Controllers/SearchController.cs` — Public mutable field
089. `Views/Admin/Index.cshtml` — Public mutable field
090. `Controllers/HomeController.cs` — Business logic inside controller
091. `Data/AuditLogRepository.cs` — Blocking call in async context
092. `Services/NotificationService.cs` — Dead code branch
093. `Controllers/HomeController.cs` — SQL concatenation (injection risk)
094. `Models/Preference.cs` — Inconsistent naming (camel vs Pascal)
095. `Models/Invoice.cs` — Missing validation and error handling
096. `Data/PreferenceRepository.cs` — Null-forgiving operator misused
097. `Controllers/MetricsController.cs` — Business logic inside view
098. `Data/ProjectRepository.cs` — Empty catch block
099. `Models/Project.cs` — Inconsistent naming (camel vs Pascal)
100. `Models/Cart.cs` — Large method with too many responsibilities
101. `Models/Cart.cs` — Large method with too many responsibilities
102. `Controllers/ReportsController.cs` — Business logic inside controller
103. `Views/Home/Index.cshtml` — Large method with too many responsibilities
104. `Controllers/OrdersController.cs` — Use of Thread.Sleep in async method
105. `Controllers/ProductsController.cs` — Use of Thread.Sleep in async method
106. `Models/Team.cs` — Blocking call in async context
107. `Controllers/BillingController.cs` — Null-forgiving operator misused
108. `Data/TeamRepository.cs` — Empty catch block
109. `Controllers/ReportsController.cs` — Magic number present
110. `Data/PreferenceRepository.cs` — SQL concatenation (injection risk)
111. `Data/AddressRepository.cs` — Hardcoded connection string
112. `Models/Invoice.cs` — Missing validation and error handling
113. `Controllers/AccountController.cs` — Broad catch (Exception)
114. `Services/PaymentService.cs` — Missing validation and error handling
115. `Models/Address.cs` — SQL concatenation (injection risk)
116. `Views/Home/Index.cshtml` — Static mutable global
117. `Models/Product.cs` — Missing validation and error handling
118. `Models/Invoice.cs` — Business logic inside controller
119. `Controllers/BillingController.cs` — Hardcoded connection string
120. `Data/OrderRepository.cs` — Copy-paste duplicate
121. `Data/UserRepository.cs` — Business logic inside controller
122. `Services/TagService.cs` — Broad catch (Exception)
123. `Controllers/SearchController.cs` — Hardcoded connection string
124. `Views/Billing/Index.cshtml` — Null-forgiving operator misused
125. `Views/Billing/Index.cshtml` — Static mutable global
126. `Data/UserRepository.cs` — Blocking call in async context
127. `Data/InvoiceRepository.cs` — Magic number present
128. `Services/PaymentService.cs` — Business logic inside view
129. `Models/Invoice.cs` — SQL concatenation (injection risk)
130. `Views/Products/Index.cshtml` — Inconsistent naming (camel vs Pascal)
131. `Controllers/AccountController.cs` — Business logic inside view
132. `Services/TagService.cs` — Broad catch (Exception)
133. `Views/Products/Index.cshtml` — Static mutable global
134. `Data/InvoiceRepository.cs` — Predictable Random used for tokens
135. `Services/UserService.cs` — Predictable Random used for tokens
136. `Views/Search/Index.cshtml` — Public mutable field
137. `Data/AddressRepository.cs` — Inconsistent naming (camel vs Pascal)
138. `Views/Search/Index.cshtml` — Business logic inside view
139. `Models/Order.cs` — Public mutable field
140. `Data/ProjectRepository.cs` — Use of Thread.Sleep in async method
141. `Utils/StringHelper.cs` — Public mutable field
142. `DuplicateUtils/StringHelper.cs` — Large method with too many responsibilities
143. `Views/Billing/Index.cshtml` — Public mutable field
144. `Services/EmailService.cs` — Business logic inside view
145. `Data/OrderRepository.cs` — Predictable Random used for tokens
146. `Views/Reports/Index.cshtml` — Magic number present
147. `Controllers/AccountController.cs` — Static mutable global
148. `Data/UserRepository.cs` — Static mutable global
149. `Services/EmailService.cs` — Missing validation and error handling
150. `Models/Product.cs` — Copy-paste duplicate
151. `Utils/StringHelper.cs` — Predictable Random used for tokens
152. `Models/Invoice.cs` — Broad catch (Exception)
153. `Services/ReportingService.cs` — Hardcoded connection string
154. `Services/ReportingService.cs` — Business logic inside controller
155. `Services/EmailService.cs` — Null-forgiving operator misused
156. `Services/PaymentService.cs` — Business logic inside controller
157. `Data/ProjectRepository.cs` — Missing validation and error handling
158. `Controllers/HomeController.cs` — Business logic inside controller
159. `Views/Account/Index.cshtml` — Predictable Random used for tokens
160. `Utils/StringHelper.cs` — Broad catch (Exception)
161. `Views/Admin/Index.cshtml` — Hardcoded connection string
162. `Models/Address.cs` — Use of Thread.Sleep in async method
163. `Data/UserRepository.cs` — Blocking call in async context
164. `Models/AuditLog.cs` — Null-forgiving operator misused
165. `Controllers/UsersController.cs` — Large method with too many responsibilities
166. `Models/Project.cs` — Large method with too many responsibilities
167. `Views/Billing/Index.cshtml` — Broad catch (Exception)
168. `Views/Reports/Index.cshtml` — Blocking call in async context
169. `Services/UserService.cs` — SQL concatenation (injection risk)
170. `Controllers/AccountController.cs` — SQL concatenation (injection risk)
171. `Data/AuditLogRepository.cs` — Copy-paste duplicate
172. `Utils/StringHelper.cs` — SQL concatenation (injection risk)
173. `Data/ProjectRepository.cs` — Missing validation and error handling
174. `Data/UserRepository.cs` — Predictable Random used for tokens
175. `Controllers/SearchController.cs` — Inconsistent naming (camel vs Pascal)
176. `Data/CartRepository.cs` — SQL concatenation (injection risk)
177. `Controllers/AccountController.cs` — Magic number present
178. `Utils/StringHelper.cs` — Hardcoded connection string
179. `Data/InvoiceRepository.cs` — SQL concatenation (injection risk)
180. `Models/AuditLog.cs` — Use of Thread.Sleep in async method
181. `DuplicateUtils/StringHelper.cs` — Use of Thread.Sleep in async method
182. `Controllers/AccountController.cs` — Static mutable global
183. `Services/PaymentService.cs` — Dead code branch
184. `Data/ProductRepository.cs` — Public mutable field
185. `Views/Metrics/Index.cshtml` — Commented-out code retained
186. `Models/User.cs` — Static mutable global
187. `Data/AddressRepository.cs` — Long switch statement smell
188. `Controllers/MetricsController.cs` — Empty catch block
189. `Views/Billing/Index.cshtml` — Predictable Random used for tokens
190. `Models/Project.cs` — Commented-out code retained
191. `DuplicateUtils/StringHelper.cs` — Business logic inside view
192. `Models/Preference.cs` — Business logic inside view
193. `Controllers/MetricsController.cs` — Inconsistent naming (camel vs Pascal)
194. `Controllers/SearchController.cs` — Business logic inside view
195. `Data/ProductRepository.cs` — Magic number present
196. `Models/Team.cs` — Blocking call in async context
197. `Data/TeamRepository.cs` — Magic number present
198. `Views/Search/Index.cshtml` — SQL concatenation (injection risk)
199. `Services/OrderService.cs` — SQL concatenation (injection risk)
200. `Data/UserRepository.cs` — Missing validation and error handling
